using System;
using System.Collections.Generic;
using System.Text;
using System.Text.RegularExpressions;
using UnityEngine;

namespace YoutubeLight
{
	internal static class HTTPHelperYoutube
	{
		public static string HtmlDecode(string value)
		{
			return value.DecodeHtmlChars();
		}

		public static string DecodeHtmlChars(this string source)
		{
			string[] array = source.Split(new string[1] { "&#x" }, StringSplitOptions.None);
			for (int i = 1; i < array.Length; i++)
			{
				int num = array[i].IndexOf(';');
				string value = array[i].Substring(0, num);
				try
				{
					int num2 = Convert.ToInt32(value, 16);
					array[i] = (char)num2 + array[i].Substring(num + 1);
				}
				catch
				{
				}
			}
			return string.Join(string.Empty, array);
		}

		public static IDictionary<string, string> ParseQueryString(string s)
		{
			if (s.Contains("?"))
			{
				s = s.Substring(s.IndexOf('?') + 1);
			}
			s = Regex.Unescape(s);
			Dictionary<string, string> dictionary = new Dictionary<string, string>();
			string[] array = Regex.Split(s, "&");
			foreach (string input in array)
			{
				string[] array2 = Regex.Split(input, "=");
				dictionary.Add(array2[0], (array2.Length != 2) ? string.Empty : UrlDecode(array2[1]));
			}
			return dictionary;
		}

		public static string ReplaceQueryStringParameter(string currentPageUrl, string paramToReplace, string newValue)
		{
			IDictionary<string, string> dictionary = ParseQueryString(currentPageUrl);
			dictionary[paramToReplace] = newValue;
			StringBuilder stringBuilder = new StringBuilder();
			bool flag = true;
			foreach (KeyValuePair<string, string> item in dictionary)
			{
				if (!flag)
				{
					stringBuilder.Append("&");
				}
				stringBuilder.Append(item.Key);
				stringBuilder.Append("=");
				stringBuilder.Append(item.Value);
				flag = false;
			}
			UriBuilder uriBuilder = new UriBuilder(currentPageUrl);
			uriBuilder.Query = stringBuilder.ToString();
			UriBuilder uriBuilder2 = uriBuilder;
			return uriBuilder2.ToString();
		}

		public static string UrlDecode(string url)
		{
			return WWW.UnEscapeURL(url);
		}
	}
}
