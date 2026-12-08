using System;
using CI.HttpClient;
using UnityEngine;
using UnityEngine.UI;

public class ExampleSceneManagerController : MonoBehaviour
{
	public Text LeftText;

	public Text RightText;

	public Slider ProgressSlider;

	public void Upload()
	{
		HttpClient httpClient = new HttpClient();
		byte[] array = new byte[1000000];
		new System.Random().NextBytes(array);
		ByteArrayContent content = new ByteArrayContent(array, "application/bytes");
		ProgressSlider.value = 0f;
		httpClient.Post(new Uri("http://httpbin.org/post"), content, HttpCompletionOption.AllResponseContent, (HttpResponseMessage<byte[]> r) =>
		{
		}, (UploadStatusMessage u) =>
		{
			LeftText.text = "Upload: " + u.PercentageComplete + "%";
			ProgressSlider.value = u.PercentageComplete;
		});
	}

	public void Download()
	{
		HttpClient httpClient = new HttpClient();
		ProgressSlider.value = 100f;
		httpClient.GetByteArray(new Uri("http://download.thinkbroadband.com/5MB.zip"), HttpCompletionOption.StreamResponseContent, (HttpResponseMessage<byte[]> r) =>
		{
			RightText.text = "Download: " + r.PercentageComplete + "%";
			ProgressSlider.value = 100 - r.PercentageComplete;
		});
	}

	public void UploadDownload()
	{
		HttpClient httpClient = new HttpClient();
		byte[] array = new byte[1000000];
		new System.Random().NextBytes(array);
		ByteArrayContent content = new ByteArrayContent(array, "application/bytes");
		ProgressSlider.value = 0f;
		httpClient.Post(new Uri("http://httpbin.org/post"), content, HttpCompletionOption.StreamResponseContent, (HttpResponseMessage<byte[]> r) =>
		{
			RightText.text = "Download: " + r.PercentageComplete + "%";
			ProgressSlider.value = 100 - r.PercentageComplete;
		}, (UploadStatusMessage u) =>
		{
			LeftText.text = "Upload: " + u.PercentageComplete + "%";
			ProgressSlider.value = u.PercentageComplete;
		});
	}

	public void Delete()
	{
		HttpClient httpClient = new HttpClient();
		httpClient.Delete(new Uri("http://httpbin.org/delete"), HttpCompletionOption.AllResponseContent, (HttpResponseMessage<byte[]> r) =>
		{
		});
	}

	public void Get()
	{
		HttpClient httpClient = new HttpClient();
		httpClient.GetByteArray(new Uri("http://httpbin.org/get"), HttpCompletionOption.AllResponseContent, (HttpResponseMessage<byte[]> r) =>
		{
		});
	}

	public void Patch()
	{
		HttpClient httpClient = new HttpClient();
		StringContent content = new StringContent("Hello World");
		httpClient.Patch(new Uri("http://httpbin.org/patch"), content, HttpCompletionOption.AllResponseContent, (HttpResponseMessage<byte[]> r) =>
		{
		});
	}

	public void Post()
	{
		HttpClient httpClient = new HttpClient();
		StringContent content = new StringContent("Hello World");
		httpClient.Post(new Uri("http://httpbin.org/post"), content, HttpCompletionOption.AllResponseContent, (HttpResponseMessage<byte[]> r) =>
		{
		});
	}

	public void Put()
	{
		HttpClient httpClient = new HttpClient();
		StringContent content = new StringContent("Hello World");
		httpClient.Put(new Uri("http://httpbin.org/put"), content, HttpCompletionOption.AllResponseContent, (HttpResponseMessage<byte[]> r) =>
		{
		});
	}
}
