using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;
using FreeJSON;
using UnityEngine;

namespace YoutubeLight
{
	public class RequestResolver : MonoBehaviour
	{
		private class ExtractionInfo
		{
			public bool RequiresDecryption { get; set; }

			public Uri Uri { get; set; }
		}

		private const string RateBypassFlag = "ratebypass";

		private const string SignatureQuery = "signature";

		public List<VideoInfo> videoInfos;

		private string urlResult;

		public IEnumerator DecryptDownloadUrl(Action<string> callback, VideoInfo videoInfo)
		{
			IDictionary<string, string> queries = HTTPHelperYoutube.ParseQueryString(videoInfo.DownloadUrl);
			if (queries.ContainsKey("signature"))
			{
				string encryptedSignature = queries["signature"];
				string jsUrl = string.Format("http://s.ytimg.com/yts/jsbin/player-{0}.js", videoInfo.HtmlPlayerVersion);
				yield return StartCoroutine(DownloadUrl(jsUrl));
				string js = urlResult;
				string functNamePattern = "\\\"signature\",\\s?([a-zA-Z0-9\\$]+)\\(";
				string funcName = Regex.Match(js, functNamePattern).Groups[1].Value;
				if (funcName.Contains("$"))
				{
					funcName = "\\" + funcName;
				}
				string funcPattern = "(?!h\\.)" + funcName + "=function\\(\\w+\\)\\{.*?\\}";
				string funcBody = Regex.Match(js, funcPattern, RegexOptions.Singleline).Value;
				string[] lines = funcBody.Split(';');
				string idReverse = string.Empty;
				string idSlice = string.Empty;
				string idCharSwap = string.Empty;
				string functionIdentifier = string.Empty;
				string operations = string.Empty;
				foreach (string line in lines.Skip(1).Take(lines.Length - 2))
				{
					if (!string.IsNullOrEmpty(idReverse) && !string.IsNullOrEmpty(idSlice) && !string.IsNullOrEmpty(idCharSwap))
					{
						break;
					}
					functionIdentifier = GetFunctionFromLine(line);
					string reReverse = string.Format("{0}:\\bfunction\\b\\(\\w+\\)", functionIdentifier);
					string reSlice = string.Format("{0}:\\bfunction\\b\\([a],b\\).(\\breturn\\b)?.?\\w+\\.", functionIdentifier);
					string reSwap = string.Format("{0}:\\bfunction\\b\\(\\w+\\,\\w\\).\\bvar\\b.\\bc=a\\b", functionIdentifier);
					if (Regex.Match(js, reReverse).Success)
					{
						idReverse = functionIdentifier;
					}
					if (Regex.Match(js, reSlice).Success)
					{
						idSlice = functionIdentifier;
					}
					if (Regex.Match(js, reSwap).Success)
					{
						idCharSwap = functionIdentifier;
					}
				}
				foreach (string line2 in lines.Skip(1).Take(lines.Length - 2))
				{
					functionIdentifier = GetFunctionFromLine(line2);
					Match match;
					Match m = (match = Regex.Match(line2, "\\(\\w+,(?<index>\\d+)\\)"));
					if (match.Success && functionIdentifier == idCharSwap)
					{
						operations = operations + "w" + m.Groups["index"].Value + " ";
					}
					m = (match = Regex.Match(line2, "\\(\\w+,(?<index>\\d+)\\)"));
					if (match.Success && functionIdentifier == idSlice)
					{
						operations = operations + "s" + m.Groups["index"].Value + " ";
					}
					if (functionIdentifier == idReverse)
					{
						operations += "r ";
					}
				}
				operations = operations.Trim();
				videoInfo.DownloadUrl = HTTPHelperYoutube.ReplaceQueryStringParameter(newValue: MagicHands.DecipherWithOperations(encryptedSignature, operations), currentPageUrl: videoInfo.DownloadUrl, paramToReplace: "signature");
				videoInfo.RequiresDecryption = false;
				callback(videoInfo.DownloadUrl);
			}
			else
			{
				yield return null;
			}
		}

		private static string GetFunctionFromLine(string currentLine)
		{
			Regex regex = new Regex("\\w+\\.(?<functionID>\\w+)\\(");
			Match match = regex.Match(currentLine);
			return match.Groups["functionID"].Value;
		}

		public IEnumerator WebGlRequest(Action<string> callback, string id, string host)
		{
			Debug.Log(host + "getvideo.php?videoid=" + id + "&type=Download");
			WWW request = new WWW(host + "getvideo.php?videoid=" + id + "&type=Download");
			yield return request;
			callback(request.text);
		}

		public IEnumerator GetDownloadUrls(Action callback, string videoUrl, bool decryptSignature = true)
		{
			if (videoUrl == null)
			{
				throw new ArgumentNullException("videoUrl");
			}
			Uri uriResult;
			if (!Uri.TryCreate(videoUrl, UriKind.Absolute, out uriResult) || (!(uriResult.Scheme == Uri.UriSchemeHttp) && !(uriResult.Scheme == Uri.UriSchemeHttps)))
			{
				videoUrl = "https://youtube.com/watch?v=" + videoUrl;
			}
			if (!TryNormalizeYoutubeUrl(videoUrl, out videoUrl))
			{
				throw new ArgumentException("URL is not a valid youtube URL!");
			}
			yield return StartCoroutine(DownloadUrl(videoUrl));
			string pageSource = urlResult;
			if (IsVideoUnavailable(pageSource))
			{
				throw new VideoNotAvailableException();
			}
			Regex dataRegex = new Regex("ytplayer\\.config\\s*=\\s*(\\{.+?\\});", RegexOptions.Multiline);
			string extractedJson = dataRegex.Match(pageSource).Result("$1");
			JsonObject json = JsonObject.Parse(extractedJson);
			string videoTitle = GetVideoTitle(json);
			IEnumerable<ExtractionInfo> downloadUrls = ExtractDownloadUrls(json);
			List<VideoInfo> infos = GetVideoInfos(downloadUrls, videoTitle).ToList();
			string htmlPlayerVersion = GetHtml5PlayerVersion(json);
			foreach (VideoInfo info in infos)
			{
				info.HtmlPlayerVersion = htmlPlayerVersion;
				if (decryptSignature && info.RequiresDecryption)
				{
					Debug.LogWarning("TO DECRYPT I RECOMMEND TO USE THE VIDEO INFO, not by here, made this to work with WebGl");
				}
			}
			videoInfos = infos;
			callback();
		}

		public static bool TryNormalizeYoutubeUrl(string url, out string normalizedUrl)
		{
			url = url.Trim();
			url = url.Replace("youtu.be/", "youtube.com/watch?v=");
			url = url.Replace("www.youtube", "youtube");
			url = url.Replace("youtube.com/embed/", "youtube.com/watch?v=");
			if (url.Contains("/v/"))
			{
				url = "https://youtube.com" + new Uri(url).AbsolutePath.Replace("/v/", "/watch?v=");
			}
			url = url.Replace("/watch#", "/watch?");
			IDictionary<string, string> dictionary = HTTPHelperYoutube.ParseQueryString(url);
			string value;
			if (!dictionary.TryGetValue("v", out value))
			{
				normalizedUrl = null;
				return false;
			}
			normalizedUrl = "https://youtube.com/watch?v=" + value;
			return true;
		}

		private static IEnumerable<ExtractionInfo> ExtractDownloadUrls(JsonObject json)
		{
			string[] splitByUrls = GetStreamMap(json).Split(',');
			string[] adaptiveFmtSplitByUrls = GetAdaptiveStreamMap(json).Split(',');
			splitByUrls = splitByUrls.Concat(adaptiveFmtSplitByUrls).ToArray();
			string[] array = splitByUrls;
			foreach (string s in array)
			{
				IDictionary<string, string> queries = HTTPHelperYoutube.ParseQueryString(s);
				bool requiresDecryption = false;
				string url;
				if (queries.ContainsKey("s") || queries.ContainsKey("sig"))
				{
					requiresDecryption = queries.ContainsKey("s");
					url = string.Format(arg2: (!queries.ContainsKey("s")) ? queries["sig"] : queries["s"], format: "{0}&{1}={2}", arg0: queries["url"], arg1: "signature");
					string fallbackHost = ((!queries.ContainsKey("fallback_host")) ? string.Empty : ("&fallback_host=" + queries["fallback_host"]));
					url += fallbackHost;
				}
				else
				{
					url = queries["url"];
				}
				url = HTTPHelperYoutube.UrlDecode(url);
				url = HTTPHelperYoutube.UrlDecode(url);
				IDictionary<string, string> parameters = HTTPHelperYoutube.ParseQueryString(url);
				if (!parameters.ContainsKey("ratebypass"))
				{
					url += string.Format("&{0}={1}", "ratebypass", "yes");
				}
				yield return new ExtractionInfo
				{
					RequiresDecryption = requiresDecryption,
					Uri = new Uri(url)
				};
			}
		}

		private static string GetAdaptiveStreamMap(JsonObject json)
		{
			string text = json.Get<JsonObject>("args").Get<string>("adaptive_fmts");
			if (string.IsNullOrEmpty(text))
			{
				text = json.Get<JsonObject>("args").Get<string>("url_encoded_fmt_stream_map");
			}
			return text.ToString();
		}

		private static string GetHtml5PlayerVersion(JsonObject json)
		{
			Regex regex = new Regex("player-(.+?).js");
			string input = json.Get<JsonObject>("assets").Get<string>("js");
			return regex.Match(input).Result("$1");
		}

		private static string GetStreamMap(JsonObject json)
		{
			string text = json.Get<JsonObject>("args").Get<string>("url_encoded_fmt_stream_map");
			if (string.IsNullOrEmpty(text) || text.Contains("been+removed"))
			{
				throw new VideoNotAvailableException("Video is removed or has an age restriction.");
			}
			return text;
		}

		private static IEnumerable<VideoInfo> GetVideoInfos(IEnumerable<ExtractionInfo> extractionInfos, string videoTitle)
		{
			List<VideoInfo> list = new List<VideoInfo>();
			foreach (ExtractionInfo extractionInfo in extractionInfos)
			{
				string s = HTTPHelperYoutube.ParseQueryString(extractionInfo.Uri.Query)["itag"];
				int formatCode = int.Parse(s);
				VideoInfo videoInfo = VideoInfo.Defaults.SingleOrDefault((VideoInfo videoInfo3) => videoInfo3.FormatCode == formatCode);
				if (videoInfo != null)
				{
					VideoInfo videoInfo2 = new VideoInfo(videoInfo);
					videoInfo2.DownloadUrl = extractionInfo.Uri.ToString();
					videoInfo2.Title = videoTitle;
					videoInfo2.RequiresDecryption = extractionInfo.RequiresDecryption;
					videoInfo = videoInfo2;
				}
				else
				{
					VideoInfo videoInfo2 = new VideoInfo(formatCode);
					videoInfo2.DownloadUrl = extractionInfo.Uri.ToString();
					videoInfo = videoInfo2;
				}
				list.Add(videoInfo);
			}
			return list;
		}

		private static string GetVideoTitle(JsonObject json)
		{
			return json.Get<JsonObject>("args").Get<string>("title");
		}

		private static bool IsVideoUnavailable(string pageSource)
		{
			return pageSource.Contains("<div id=\"watch-player-unavailable\">");
		}

		private IEnumerator DownloadUrl(string url)
		{
			WWW request = new WWW(url, null, new Dictionary<string, string> { { "User-Agent", "Golang_Spider_Bot/3.0" } });
			yield return request;
			urlResult = request.text;
		}

		private static void ThrowYoutubeParseException(Exception innerException, string videoUrl)
		{
			throw new YoutubeParseException("Could not parse the Youtube page for URL " + videoUrl + "\nThis may be due to a change of the Youtube page structure.\nPlease report this bug at kelvinparkour@gmail.com with a subject message 'Parse Error' ", innerException);
		}
	}
}
