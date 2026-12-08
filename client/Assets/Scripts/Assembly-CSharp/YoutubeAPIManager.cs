using System;
using System.Collections;
using SimpleJSON;
using UnityEngine;

public class YoutubeAPIManager : MonoBehaviour
{
	public enum YoutubeSearchOrderFilter
	{
		none = 0,
		date = 1,
		rating = 2,
		relevance = 3,
		title = 4,
		videoCount = 5,
		viewCount = 6
	}

	public enum YoutubeSafeSearchFilter
	{
		none = 0,
		moderate = 1,
		strict = 2
	}

	private const string APIKey = "AIzaSyDaSOe8O7gQsrU-DGAj3IoOSWMXDkbwmis";

	private YoutubeData data;

	private YoutubeData[] searchResults;

	private YoutubeComments[] comments;

	private YoutubePlaylistItems[] playslistItems;

	private YoutubeChannel[] channels;

	public void GetVideoData(string videoId, Action<YoutubeData> callback)
	{
		StartCoroutine(LoadSingleVideo(videoId, callback));
	}

	private void Start()
	{
		Debug.LogWarning("REMEMBER TO CHANGE THE API KEY TO YOUR OWN KEY - REMOVE THIS IF YOU CHANGED");
	}

	public void GetChannelVideos(string channelId, int maxResults, Action<YoutubeData[]> callback)
	{
		StartCoroutine(GetVideosFromChannel(channelId, maxResults, callback));
	}

	public void Search(string keyword, int maxResult, YoutubeSearchOrderFilter order, YoutubeSafeSearchFilter safeSearch, Action<YoutubeData[]> callback)
	{
		StartCoroutine(YoutubeSearch(keyword, maxResult, order, safeSearch, callback));
	}

	public void SearchForChannels(string keyword, int maxResult, YoutubeSearchOrderFilter order, YoutubeSafeSearchFilter safeSearch, Action<YoutubeChannel[]> callback)
	{
		StartCoroutine(YoutubeSearchChannel(keyword, maxResult, order, safeSearch, callback));
	}

	public void SearchByCategory(string keyword, string category, int maxResult, YoutubeSearchOrderFilter order, YoutubeSafeSearchFilter safeSearch, Action<YoutubeData[]> callback)
	{
		StartCoroutine(YoutubeSearchUsingCategory(keyword, category, maxResult, order, safeSearch, callback));
	}

	public void SearchByLocation(string keyword, int maxResult, int locationRadius, float latitude, float longitude, YoutubeSearchOrderFilter order, YoutubeSafeSearchFilter safeSearch, Action<YoutubeData[]> callback)
	{
		StartCoroutine(YoutubeSearchByLocation(keyword, maxResult, locationRadius, latitude, longitude, order, safeSearch, callback));
	}

	public void GetComments(string videoId, Action<YoutubeComments[]> callback)
	{
		StartCoroutine(YoutubeCallComments(videoId, callback));
	}

	public void GetPlaylistItems(string playlistId, int maxResults, Action<YoutubePlaylistItems[]> callback)
	{
		StartCoroutine(YoutubeCallPlaylist(playlistId, maxResults, callback));
	}

	private IEnumerator GetVideosFromChannel(string channelId, int maxResults, Action<YoutubeData[]> callback)
	{
		WWW call = new WWW("https://www.googleapis.com/youtube/v3/search?order=date&type=video&part=snippet&channelId=" + channelId + "&maxResults=" + maxResults + "&key=AIzaSyDaSOe8O7gQsrU-DGAj3IoOSWMXDkbwmis");
		yield return call;
		Debug.Log(call.url);
		JSONNode result = JSON.Parse(call.text);
		searchResults = new YoutubeData[result["items"].Count];
		for (int itemsCounter = 0; itemsCounter < searchResults.Length; itemsCounter++)
		{
			searchResults[itemsCounter] = new YoutubeData();
			searchResults[itemsCounter].id = result["items"][itemsCounter]["id"]["videoId"];
			SetSnippet(result["items"][itemsCounter]["snippet"], out searchResults[itemsCounter].snippet);
		}
		callback(searchResults);
	}

	private IEnumerator YoutubeCallPlaylist(string playlistId, int maxResults, Action<YoutubePlaylistItems[]> callback)
	{
		WWW call = new WWW("https://www.googleapis.com/youtube/v3/playlistItems/?playlistId=" + playlistId + "&maxResults=" + maxResults + "&part=snippet%2CcontentDetails&key=AIzaSyDaSOe8O7gQsrU-DGAj3IoOSWMXDkbwmis");
		yield return call;
		Debug.Log(call.url);
		JSONNode result = JSON.Parse(call.text);
		playslistItems = new YoutubePlaylistItems[result["items"].Count];
		for (int itemsCounter = 0; itemsCounter < playslistItems.Length; itemsCounter++)
		{
			playslistItems[itemsCounter] = new YoutubePlaylistItems();
			playslistItems[itemsCounter].videoId = result["items"][itemsCounter]["snippet"]["resourceId"]["videoId"];
			SetSnippet(result["items"][itemsCounter]["snippet"], out playslistItems[itemsCounter].snippet);
		}
		callback(playslistItems);
	}

	private IEnumerator YoutubeCallComments(string videoId, Action<YoutubeComments[]> callback)
	{
		WWW call = new WWW("https://www.googleapis.com/youtube/v3/commentThreads/?videoId=" + videoId + "&part=snippet%2Creplies&key=AIzaSyDaSOe8O7gQsrU-DGAj3IoOSWMXDkbwmis");
		yield return call;
		Debug.Log(call.url);
		JSONNode result = JSON.Parse(call.text);
		comments = new YoutubeComments[result["items"].Count];
		for (int itemsCounter = 0; itemsCounter < comments.Length; itemsCounter++)
		{
			comments[itemsCounter] = new YoutubeComments();
			SetComment(result["items"][itemsCounter]["snippet"], out comments[itemsCounter]);
		}
		callback(comments);
	}

	private IEnumerator YoutubeSearchUsingCategory(string keyword, string category, int maxresult, YoutubeSearchOrderFilter order, YoutubeSafeSearchFilter safeSearch, Action<YoutubeData[]> callback)
	{
		keyword = keyword.Replace(" ", "%20");
		category = category.Replace(" ", "%20");
		string orderFilter = string.Empty;
		if (order != YoutubeSearchOrderFilter.none)
		{
			orderFilter = "&order=" + order;
		}
		string safeSearchFilter = "&safeSearch=" + safeSearch;
		WWW call = new WWW("https://www.googleapis.com/youtube/v3/search/?q=" + keyword + "&category=" + category + "&maxResults=" + maxresult + "&type=video&part=snippet,id&key=AIzaSyDaSOe8O7gQsrU-DGAj3IoOSWMXDkbwmis" + orderFilter + string.Empty + safeSearchFilter);
		yield return call;
		Debug.Log(call.url);
		JSONNode result = JSON.Parse(call.text);
		searchResults = new YoutubeData[result["items"].Count];
		Debug.Log(searchResults.Length);
		for (int itemsCounter = 0; itemsCounter < searchResults.Length; itemsCounter++)
		{
			searchResults[itemsCounter] = new YoutubeData();
			searchResults[itemsCounter].id = result["items"][itemsCounter]["id"]["videoId"];
			SetSnippet(result["items"][itemsCounter]["snippet"], out searchResults[itemsCounter].snippet);
		}
		callback(searchResults);
	}

	private IEnumerator YoutubeSearchChannel(string keyword, int maxresult, YoutubeSearchOrderFilter order, YoutubeSafeSearchFilter safeSearch, Action<YoutubeChannel[]> callback)
	{
		keyword = keyword.Replace(" ", "%20");
		string orderFilter = string.Empty;
		if (order != YoutubeSearchOrderFilter.none)
		{
			orderFilter = "&order=" + order;
		}
		string safeSearchFilter = "&safeSearch=" + safeSearch;
		WWW call = new WWW("https://www.googleapis.com/youtube/v3/search/?q=" + keyword + "&type=channel&maxResults=" + maxresult + "&part=snippet,id&key=AIzaSyDaSOe8O7gQsrU-DGAj3IoOSWMXDkbwmis" + orderFilter + string.Empty + safeSearchFilter);
		yield return call;
		Debug.Log(call.url);
		JSONNode result = JSON.Parse(call.text);
		channels = new YoutubeChannel[result["items"].Count];
		for (int itemsCounter = 0; itemsCounter < channels.Length; itemsCounter++)
		{
			channels[itemsCounter] = new YoutubeChannel();
			channels[itemsCounter].id = result["items"][itemsCounter]["id"]["channelId"];
			channels[itemsCounter].title = result["items"][itemsCounter]["snippet"]["title"];
			channels[itemsCounter].description = result["items"][itemsCounter]["snippet"]["description"];
			channels[itemsCounter].thumbnail = result["items"][itemsCounter]["snippet"]["thumbnails"]["high"]["url"];
		}
		callback(channels);
	}

	private IEnumerator YoutubeSearch(string keyword, int maxresult, YoutubeSearchOrderFilter order, YoutubeSafeSearchFilter safeSearch, Action<YoutubeData[]> callback)
	{
		keyword = keyword.Replace(" ", "%20");
		string orderFilter = string.Empty;
		if (order != YoutubeSearchOrderFilter.none)
		{
			orderFilter = "&order=" + order;
		}
		string safeSearchFilter = "&safeSearch=" + safeSearch;
		WWW call = new WWW("https://www.googleapis.com/youtube/v3/search/?q=" + keyword + "&type=video&maxResults=" + maxresult + "&part=snippet,id&key=AIzaSyDaSOe8O7gQsrU-DGAj3IoOSWMXDkbwmis" + orderFilter + string.Empty + safeSearchFilter);
		yield return call;
		Debug.Log(call.url);
		JSONNode result = JSON.Parse(call.text);
		searchResults = new YoutubeData[result["items"].Count];
		Debug.Log(searchResults.Length);
		for (int itemsCounter = 0; itemsCounter < searchResults.Length; itemsCounter++)
		{
			searchResults[itemsCounter] = new YoutubeData();
			searchResults[itemsCounter].id = result["items"][itemsCounter]["id"]["videoId"];
			SetSnippet(result["items"][itemsCounter]["snippet"], out searchResults[itemsCounter].snippet);
		}
		callback(searchResults);
	}

	private IEnumerator YoutubeSearchByLocation(string keyword, int maxResult, int locationRadius, float latitude, float longitude, YoutubeSearchOrderFilter order, YoutubeSafeSearchFilter safeSearch, Action<YoutubeData[]> callback)
	{
		keyword = keyword.Replace(" ", "%20");
		string orderFilter = string.Empty;
		if (order != YoutubeSearchOrderFilter.none)
		{
			orderFilter = "&order=" + order;
		}
		string safeSearchFilter = "&safeSearch=" + safeSearch;
		WWW call = new WWW("https://www.googleapis.com/youtube/v3/search/?type=video&q=" + keyword + "&type=video&locationRadius=" + locationRadius + "mi&location=" + latitude + "%2C" + longitude + "&part=snippet,id&maxResults=" + maxResult + "&key=AIzaSyDaSOe8O7gQsrU-DGAj3IoOSWMXDkbwmis" + orderFilter + string.Empty + safeSearchFilter);
		yield return call;
		Debug.Log(call.url);
		JSONNode result = JSON.Parse(call.text);
		searchResults = new YoutubeData[result["items"].Count];
		Debug.Log(searchResults.Length);
		for (int itemsCounter = 0; itemsCounter < searchResults.Length; itemsCounter++)
		{
			searchResults[itemsCounter] = new YoutubeData();
			searchResults[itemsCounter].id = result["items"][itemsCounter]["id"]["videoId"];
			SetSnippet(result["items"][itemsCounter]["snippet"], out searchResults[itemsCounter].snippet);
		}
		callback(searchResults);
	}

	private IEnumerator LoadSingleVideo(string videoId, Action<YoutubeData> callback)
	{
		WWW call = new WWW("https://www.googleapis.com/youtube/v3/videos?id=" + videoId + "&part=snippet,id,contentDetails,statistics&key=AIzaSyDaSOe8O7gQsrU-DGAj3IoOSWMXDkbwmis");
		yield return call;
		data = new YoutubeData();
		JSONNode result = JSON.Parse(call.text);
		result = result["items"][0];
		data.id = result["id"];
		SetSnippet(result["snippet"], out data.snippet);
		SetStatistics(result["statistics"], out data.statistics);
		SetContentDetails(result["contentDetails"], out data.contentDetails);
		callback(data);
	}

	private void SetSnippet(JSONNode resultSnippet, out YoutubeSnippet data)
	{
		data = new YoutubeSnippet();
		data.publishedAt = resultSnippet["publishedAt"];
		data.channelId = resultSnippet["channelId"];
		data.title = resultSnippet["title"];
		data.description = resultSnippet["description"];
		data.thumbnails = new YoutubeTumbnails();
		data.thumbnails.defaultThumbnail = new YoutubeThumbnailData();
		data.thumbnails.defaultThumbnail.url = resultSnippet["thumbnails"]["default"]["url"];
		data.thumbnails.defaultThumbnail.width = resultSnippet["thumbnails"]["default"]["width"];
		data.thumbnails.defaultThumbnail.height = resultSnippet["thumbnails"]["default"]["height"];
		data.thumbnails.mediumThumbnail = new YoutubeThumbnailData();
		data.thumbnails.mediumThumbnail.url = resultSnippet["thumbnails"]["medium"]["url"];
		data.thumbnails.mediumThumbnail.width = resultSnippet["thumbnails"]["medium"]["width"];
		data.thumbnails.mediumThumbnail.height = resultSnippet["thumbnails"]["medium"]["height"];
		data.thumbnails.highThumbnail = new YoutubeThumbnailData();
		data.thumbnails.highThumbnail.url = resultSnippet["thumbnails"]["high"]["url"];
		data.thumbnails.highThumbnail.width = resultSnippet["thumbnails"]["high"]["width"];
		data.thumbnails.highThumbnail.height = resultSnippet["thumbnails"]["high"]["height"];
		data.thumbnails.standardThumbnail = new YoutubeThumbnailData();
		data.thumbnails.standardThumbnail.url = resultSnippet["thumbnails"]["standard"]["url"];
		data.thumbnails.standardThumbnail.width = resultSnippet["thumbnails"]["standard"]["width"];
		data.thumbnails.standardThumbnail.height = resultSnippet["thumbnails"]["standard"]["height"];
		data.channelTitle = resultSnippet["channelTitle"];
		data.tags = new string[resultSnippet["tags"].Count];
		for (int i = 0; i < data.tags.Length; i++)
		{
			data.tags[i] = resultSnippet["tags"][i];
		}
		data.categoryId = resultSnippet["categoryId"];
	}

	private void SetStatistics(JSONNode resultStatistics, out YoutubeStatistics data)
	{
		data = new YoutubeStatistics();
		data.viewCount = resultStatistics["viewCount"];
		data.likeCount = resultStatistics["likeCount"];
		data.dislikeCount = resultStatistics["dislikeCount"];
		data.favoriteCount = resultStatistics["favoriteCount"];
		data.commentCount = resultStatistics["commentCount"];
	}

	private void SetContentDetails(JSONNode resultContentDetails, out YoutubeContentDetails data)
	{
		data = new YoutubeContentDetails();
		data.duration = resultContentDetails["duration"];
		data.dimension = resultContentDetails["dimension"];
		data.definition = resultContentDetails["definition"];
		data.caption = resultContentDetails["caption"];
		data.licensedContent = resultContentDetails["licensedContent"];
		data.projection = resultContentDetails["projection"];
	}

	private void SetComment(JSONNode commentsData, out YoutubeComments data)
	{
		data = new YoutubeComments();
		data.videoId = commentsData["videoId"];
		JSONNode jSONNode = commentsData["topLevelComment"]["snippet"];
		data.authorDisplayName = jSONNode["authorDisplayName"];
		data.authorProfileImageUrl = jSONNode["authorProfileImageUrl"];
		data.authorChannelUrl = jSONNode["authorChannelUrl"];
		data.authorChannelId = jSONNode["authorChannelId"]["value"];
		data.textDisplay = jSONNode["textDisplay"];
		data.textOriginal = jSONNode["textOriginal"];
		data.canRate = jSONNode["canRate"].AsBool;
		data.viewerRating = jSONNode["viewerRating"];
		data.likeCount = jSONNode["likeCount"].AsInt;
		data.publishedAt = jSONNode["publishedAt"];
		data.updatedAt = jSONNode["updatedAt"];
	}
}
