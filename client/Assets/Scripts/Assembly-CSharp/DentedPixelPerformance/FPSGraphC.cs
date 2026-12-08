using System;
using System.Collections;
using System.Diagnostics;
using UnityEngine;

namespace DentedPixelPerformance
{
	public class FPSGraphC : MonoBehaviour
	{
		public enum GraphPositioning
		{
			TopLeft = 0,
			TopRight = 1,
			BottomLeft = 2,
			BottomRight = 3
		}

		private enum FPSGraphViewMode
		{
			graphing = 0,
			totalperformance = 1,
			assetbreakdown = 2
		}

		private const float fpsMeasurePeriod = 0.5f;

		private Material mat;

		public bool switchToMainCamera = true;

		public bool showPerformanceOnClick = true;

		public bool showFPSNumber;

		public bool audioFeedback;

		public float audioFeedbackVolume = 0.5f;

		public int graphMultiply = 2;

		public GraphPositioning graphPositioning;

		public Vector2 graphPosition = new Vector2(0f, 0f);

		public int frameHistoryLength = 120;

		public Color CpuColor = new Color(53f / 255f, 8f / 15f, 167f / 255f, 1f);

		public Color RenderColor = new Color(112f / 255f, 156f / 255f, 6f / 255f, 1f);

		public Color OtherColor = new Color(193f / 255f, 108f / 255f, 1f / 255f, 1f);

		public bool useMinFPS;

		public int minFPS = 20;

		private static readonly int[] numberBits = new int[195]
		{
			1, 1, 1, 0, 1, 1, 1, 0, 1, 1,
			1, 0, 1, 1, 1, 0, 0, 0, 1, 0,
			1, 1, 1, 0, 1, 1, 1, 0, 0, 1,
			0, 0, 1, 1, 1, 0, 0, 0, 1, 1,
			0, 1, 0, 0, 1, 0, 0, 0, 1, 0,
			0, 0, 0, 1, 0, 0, 0, 1, 0, 0,
			0, 1, 0, 1, 0, 1, 0, 0, 1, 0,
			0, 1, 0, 1, 0, 0, 0, 1, 1, 0,
			1, 0, 0, 1, 0, 0, 0, 0, 1, 0,
			0, 1, 1, 0, 1, 1, 1, 0, 1, 1,
			1, 0, 1, 1, 1, 0, 0, 0, 1, 0,
			1, 1, 1, 0, 1, 1, 1, 1, 0, 1,
			0, 1, 1, 0, 0, 1, 0, 1, 0, 0,
			0, 1, 0, 1, 0, 1, 0, 1, 0, 0,
			0, 1, 0, 0, 0, 0, 0, 1, 0, 1,
			0, 1, 0, 1, 0, 1, 1, 1, 1, 0,
			0, 1, 0, 0, 0, 1, 0, 0, 1, 1,
			1, 0, 0, 0, 1, 0, 1, 1, 1, 0,
			1, 1, 1, 0, 1, 1, 1, 0, 1, 1,
			1, 0, 1, 1, 1
		};

		private static readonly int[] fpsBits = new int[44]
		{
			1, 0, 0, 0, 1, 0, 0, 0, 1, 1,
			1, 1, 1, 0, 0, 1, 1, 1, 0, 0,
			1, 1, 1, 0, 0, 0, 1, 0, 1, 0,
			1, 1, 0, 0, 1, 1, 0, 1, 1, 1,
			0, 1, 1, 1
		};

		private static readonly int[] mbBits = new int[36]
		{
			1, 0, 1, 0, 1, 0, 1, 1, 1, 1,
			0, 1, 0, 1, 0, 1, 0, 1, 1, 1,
			1, 1, 1, 0, 1, 1, 1, 0, 0, 0,
			0, 0, 0, 1, 0, 0
		};

		private static readonly Color[] graphKeys = new Color[475]
		{
			new Color(1f, 1f, 1f, 0f),
			new Color(1f, 1f, 1f, 0f),
			new Color(1f, 1f, 1f, 0f),
			new Color(1f, 1f, 1f, 0f),
			new Color(1f, 1f, 1f, 0f),
			new Color(1f, 1f, 1f, 0f),
			new Color(1f, 1f, 1f, 0f),
			new Color(1f, 1f, 1f, 0f),
			new Color(1f, 1f, 1f, 0f),
			new Color(1f, 1f, 1f, 1f),
			new Color(1f, 1f, 1f, 1f),
			new Color(1f, 1f, 1f, 1f),
			new Color(1f, 1f, 1f, 0f),
			new Color(1f, 1f, 1f, 0f),
			new Color(1f, 1f, 1f, 1f),
			new Color(1f, 1f, 1f, 0f),
			new Color(1f, 1f, 1f, 0f),
			new Color(1f, 1f, 1f, 1f),
			new Color(1f, 1f, 1f, 0f),
			new Color(1f, 1f, 1f, 1f),
			new Color(1f, 1f, 1f, 0f),
			new Color(1f, 1f, 1f, 1f),
			new Color(1f, 1f, 1f, 1f),
			new Color(1f, 1f, 1f, 1f),
			new Color(1f, 1f, 1f, 0f),
			new Color(1f, 1f, 1f, 1f),
			new Color(1f, 1f, 1f, 0f),
			new Color(1f, 1f, 1f, 0f),
			new Color(1f, 1f, 1f, 0f),
			new Color(1f, 1f, 1f, 0f),
			new Color(1f, 1f, 1f, 0f),
			new Color(1f, 1f, 1f, 0f),
			new Color(1f, 1f, 1f, 0f),
			new Color(1f, 1f, 1f, 0f),
			new Color(1f, 1f, 1f, 0f),
			new Color(1f, 1f, 1f, 0f),
			new Color(1f, 1f, 1f, 0f),
			new Color(1f, 1f, 1f, 0f),
			new Color(1f, 1f, 1f, 0f),
			new Color(1f, 1f, 1f, 0f),
			new Color(1f, 1f, 1f, 0f),
			new Color(1f, 1f, 1f, 0f),
			new Color(1f, 1f, 1f, 1f),
			new Color(1f, 1f, 1f, 1f),
			new Color(1f, 1f, 1f, 1f),
			new Color(1f, 1f, 1f, 0f),
			new Color(1f, 1f, 1f, 1f),
			new Color(1f, 1f, 1f, 0f),
			new Color(1f, 1f, 1f, 0f),
			new Color(1f, 1f, 1f, 0f),
			new Color(1f, 1f, 1f, 1f),
			new Color(1f, 1f, 1f, 1f),
			new Color(1f, 1f, 1f, 1f),
			new Color(1f, 1f, 1f, 0f),
			new Color(1f, 1f, 1f, 0f),
			new Color(1f, 1f, 1f, 0f),
			new Color(1f, 1f, 1f, 0f),
			new Color(1f, 1f, 1f, 0f),
			new Color(1f, 1f, 1f, 0f),
			new Color(1f, 1f, 1f, 0f),
			new Color(1f, 1f, 1f, 0f),
			new Color(1f, 1f, 1f, 0f),
			new Color(1f, 1f, 1f, 0f),
			new Color(1f, 1f, 1f, 0f),
			new Color(1f, 1f, 1f, 0f),
			new Color(1f, 1f, 1f, 0f),
			new Color(1f, 1f, 1f, 0f),
			new Color(1f, 1f, 1f, 0f),
			new Color(1f, 1f, 1f, 0f),
			new Color(1f, 1f, 1f, 1f),
			new Color(1f, 1f, 1f, 0f),
			new Color(1f, 1f, 1f, 0f),
			new Color(1f, 1f, 1f, 0f),
			new Color(1f, 1f, 1f, 1f),
			new Color(1f, 1f, 1f, 1f),
			new Color(1f, 1f, 1f, 1f),
			new Color(1f, 1f, 1f, 0f),
			new Color(1f, 1f, 1f, 1f),
			new Color(1f, 1f, 1f, 0f),
			new Color(1f, 1f, 1f, 1f),
			new Color(1f, 1f, 1f, 0f),
			new Color(1f, 1f, 1f, 1f),
			new Color(1f, 1f, 1f, 1f),
			new Color(1f, 1f, 1f, 1f),
			new Color(1f, 1f, 1f, 0f),
			new Color(1f, 1f, 1f, 1f),
			new Color(1f, 1f, 1f, 1f),
			new Color(1f, 1f, 1f, 1f),
			new Color(1f, 1f, 1f, 0f),
			new Color(1f, 1f, 1f, 1f),
			new Color(1f, 1f, 1f, 0f),
			new Color(1f, 1f, 1f, 0f),
			new Color(1f, 1f, 1f, 0f),
			new Color(1f, 1f, 1f, 0f),
			new Color(1f, 1f, 1f, 0f),
			new Color(1f, 1f, 1f, 0f),
			new Color(1f, 1f, 1f, 0f),
			new Color(1f, 1f, 1f, 0f),
			new Color(1f, 1f, 1f, 0f),
			new Color(1f, 1f, 1f, 0f),
			new Color(1f, 1f, 1f, 0f),
			new Color(1f, 1f, 1f, 0f),
			new Color(1f, 1f, 1f, 0f),
			new Color(1f, 1f, 1f, 0f),
			new Color(1f, 1f, 1f, 1f),
			new Color(1f, 1f, 1f, 0f),
			new Color(1f, 1f, 1f, 1f),
			new Color(1f, 1f, 1f, 0f),
			new Color(1f, 1f, 1f, 0f),
			new Color(1f, 1f, 1f, 1f),
			new Color(1f, 1f, 1f, 0f),
			new Color(1f, 1f, 1f, 0f),
			new Color(1f, 1f, 1f, 1f),
			new Color(1f, 1f, 1f, 0f),
			new Color(1f, 1f, 1f, 1f),
			new Color(1f, 1f, 1f, 0f),
			new Color(1f, 1f, 1f, 1f),
			new Color(1f, 1f, 1f, 0f),
			new Color(1f, 1f, 1f, 0f),
			new Color(1f, 1f, 1f, 0f),
			new Color(1f, 1f, 1f, 1f),
			new Color(1f, 1f, 1f, 0f),
			new Color(1f, 1f, 1f, 0f),
			new Color(1f, 1f, 1f, 0f),
			new Color(1f, 1f, 1f, 0f),
			new Color(1f, 1f, 1f, 0f),
			new Color(1f, 1f, 1f, 0f),
			new Color(1f, 1f, 1f, 0f),
			new Color(1f, 1f, 1f, 0f),
			new Color(1f, 1f, 1f, 0f),
			new Color(1f, 1f, 1f, 0f),
			new Color(1f, 1f, 1f, 0f),
			new Color(1f, 1f, 1f, 0f),
			new Color(1f, 1f, 1f, 0f),
			new Color(1f, 1f, 1f, 0f),
			new Color(1f, 1f, 1f, 0f),
			new Color(1f, 1f, 1f, 0f),
			new Color(1f, 1f, 1f, 1f),
			new Color(1f, 1f, 1f, 0f),
			new Color(1f, 1f, 1f, 0f),
			new Color(1f, 1f, 1f, 0f),
			new Color(1f, 1f, 1f, 1f),
			new Color(1f, 1f, 1f, 1f),
			new Color(1f, 1f, 1f, 1f),
			new Color(1f, 1f, 1f, 0f),
			new Color(1f, 1f, 1f, 1f),
			new Color(1f, 1f, 1f, 0f),
			new Color(1f, 1f, 1f, 1f),
			new Color(1f, 1f, 1f, 0f),
			new Color(1f, 1f, 1f, 0f),
			new Color(1f, 1f, 1f, 0f),
			new Color(1f, 1f, 1f, 0f),
			new Color(1f, 1f, 1f, 0f),
			new Color(1f, 1f, 1f, 0f),
			new Color(1f, 1f, 1f, 0f),
			new Color(1f, 1f, 1f, 0f),
			new Color(1f, 1f, 1f, 0f),
			new Color(1f, 1f, 1f, 0f),
			new Color(1f, 1f, 1f, 0f),
			new Color(1f, 1f, 1f, 0f),
			new Color(1f, 1f, 1f, 0f),
			new Color(1f, 1f, 1f, 0f),
			new Color(1f, 1f, 1f, 0f),
			new Color(1f, 1f, 1f, 0f),
			new Color(1f, 1f, 1f, 1f),
			new Color(1f, 1f, 1f, 0f),
			new Color(1f, 1f, 1f, 0f),
			new Color(1f, 1f, 1f, 0f),
			new Color(1f, 1f, 1f, 1f),
			new Color(1f, 1f, 1f, 0f),
			new Color(1f, 1f, 1f, 0f),
			new Color(1f, 1f, 1f, 0f),
			new Color(1f, 1f, 1f, 1f),
			new Color(1f, 1f, 1f, 0f),
			new Color(1f, 1f, 1f, 1f),
			new Color(1f, 1f, 1f, 0f),
			new Color(1f, 1f, 1f, 1f),
			new Color(1f, 1f, 1f, 0f),
			new Color(1f, 1f, 1f, 1f),
			new Color(1f, 1f, 1f, 0f),
			new Color(1f, 1f, 1f, 1f),
			new Color(1f, 1f, 1f, 0f),
			new Color(1f, 1f, 1f, 0f),
			new Color(1f, 1f, 1f, 0f),
			new Color(1f, 1f, 1f, 1f),
			new Color(1f, 1f, 1f, 0f),
			new Color(1f, 1f, 1f, 0f),
			new Color(1f, 1f, 1f, 0f),
			new Color(1f, 1f, 1f, 0f),
			new Color(1f, 1f, 1f, 0f),
			new Color(1f, 1f, 1f, 0f),
			new Color(1f, 1f, 1f, 0f),
			new Color(1f, 1f, 1f, 0f),
			new Color(1f, 1f, 1f, 0f),
			new Color(1f, 1f, 1f, 0f),
			new Color(1f, 1f, 1f, 0f),
			new Color(1f, 1f, 1f, 0f),
			new Color(1f, 1f, 1f, 0f),
			new Color(1f, 1f, 1f, 0f),
			new Color(1f, 1f, 1f, 1f),
			new Color(1f, 1f, 1f, 0f),
			new Color(1f, 1f, 1f, 1f),
			new Color(1f, 1f, 1f, 0f),
			new Color(1f, 1f, 1f, 0f),
			new Color(1f, 1f, 1f, 1f),
			new Color(1f, 1f, 1f, 0f),
			new Color(1f, 1f, 1f, 0f),
			new Color(1f, 1f, 1f, 1f),
			new Color(1f, 1f, 1f, 0f),
			new Color(1f, 1f, 1f, 1f),
			new Color(1f, 1f, 1f, 0f),
			new Color(1f, 1f, 1f, 1f),
			new Color(1f, 1f, 1f, 1f),
			new Color(1f, 1f, 1f, 1f),
			new Color(1f, 1f, 1f, 0f),
			new Color(1f, 1f, 1f, 1f),
			new Color(1f, 1f, 1f, 1f),
			new Color(1f, 1f, 1f, 0f),
			new Color(1f, 1f, 1f, 0f),
			new Color(1f, 1f, 1f, 0f),
			new Color(1f, 1f, 1f, 0f),
			new Color(1f, 1f, 1f, 0f),
			new Color(1f, 1f, 1f, 0f),
			new Color(1f, 1f, 1f, 0f),
			new Color(1f, 1f, 1f, 0f),
			new Color(1f, 1f, 1f, 0f),
			new Color(1f, 1f, 1f, 0f),
			new Color(1f, 1f, 1f, 0f),
			new Color(1f, 1f, 1f, 0f),
			new Color(1f, 1f, 1f, 0f),
			new Color(1f, 1f, 1f, 0f),
			new Color(1f, 1f, 1f, 0f),
			new Color(1f, 1f, 1f, 1f),
			new Color(1f, 1f, 1f, 0f),
			new Color(1f, 1f, 1f, 0f),
			new Color(1f, 1f, 1f, 0f),
			new Color(1f, 1f, 1f, 1f),
			new Color(1f, 1f, 1f, 0f),
			new Color(1f, 1f, 1f, 1f),
			new Color(1f, 1f, 1f, 0f),
			new Color(1f, 1f, 1f, 1f),
			new Color(1f, 1f, 1f, 0f),
			new Color(1f, 1f, 1f, 1f),
			new Color(1f, 1f, 1f, 0f),
			new Color(1f, 1f, 1f, 0f),
			new Color(1f, 1f, 1f, 0f),
			new Color(1f, 1f, 1f, 0f),
			new Color(1f, 1f, 1f, 0f),
			new Color(1f, 1f, 1f, 0f),
			new Color(1f, 1f, 1f, 0f),
			new Color(1f, 1f, 1f, 0f),
			new Color(1f, 1f, 1f, 0f),
			new Color(1f, 1f, 1f, 0f),
			new Color(1f, 1f, 1f, 0f),
			new Color(1f, 1f, 1f, 0f),
			new Color(1f, 1f, 1f, 0f),
			new Color(1f, 1f, 1f, 0f),
			new Color(1f, 1f, 1f, 0f),
			new Color(1f, 1f, 1f, 0f),
			new Color(1f, 1f, 1f, 1f),
			new Color(1f, 1f, 1f, 1f),
			new Color(1f, 1f, 1f, 0f),
			new Color(1f, 1f, 1f, 0f),
			new Color(1f, 1f, 1f, 1f),
			new Color(1f, 1f, 1f, 1f),
			new Color(1f, 1f, 1f, 1f),
			new Color(1f, 1f, 1f, 0f),
			new Color(1f, 1f, 1f, 1f),
			new Color(1f, 1f, 1f, 0f),
			new Color(1f, 1f, 1f, 1f),
			new Color(1f, 1f, 1f, 0f),
			new Color(1f, 1f, 1f, 1f),
			new Color(1f, 1f, 1f, 0f),
			new Color(1f, 1f, 1f, 1f),
			new Color(1f, 1f, 1f, 0f),
			new Color(1f, 1f, 1f, 1f),
			new Color(1f, 1f, 1f, 1f),
			new Color(1f, 1f, 1f, 1f),
			new Color(1f, 1f, 1f, 0f),
			new Color(1f, 1f, 1f, 1f),
			new Color(1f, 1f, 1f, 1f),
			new Color(1f, 1f, 1f, 0f),
			new Color(1f, 1f, 1f, 0f),
			new Color(1f, 1f, 1f, 0f),
			new Color(1f, 1f, 1f, 0f),
			new Color(1f, 1f, 1f, 0f),
			new Color(1f, 1f, 1f, 0f),
			new Color(1f, 1f, 1f, 0f),
			new Color(1f, 1f, 1f, 0f),
			new Color(1f, 1f, 1f, 0f),
			new Color(1f, 1f, 1f, 0f),
			new Color(1f, 1f, 1f, 0f),
			new Color(1f, 1f, 1f, 0f),
			new Color(1f, 1f, 1f, 0f),
			new Color(1f, 1f, 1f, 1f),
			new Color(1f, 1f, 1f, 1f),
			new Color(1f, 1f, 1f, 1f),
			new Color(1f, 1f, 1f, 0f),
			new Color(1f, 1f, 1f, 1f),
			new Color(1f, 1f, 1f, 1f),
			new Color(1f, 1f, 1f, 1f),
			new Color(1f, 1f, 1f, 0f),
			new Color(1f, 1f, 1f, 1f),
			new Color(1f, 1f, 1f, 1f),
			new Color(1f, 1f, 1f, 1f),
			new Color(1f, 1f, 1f, 0f),
			new Color(1f, 1f, 1f, 1f),
			new Color(1f, 1f, 1f, 1f),
			new Color(1f, 1f, 1f, 1f),
			new Color(1f, 1f, 1f, 0f),
			new Color(1f, 1f, 1f, 1f),
			new Color(1f, 1f, 1f, 0f),
			new Color(1f, 1f, 1f, 1f),
			new Color(1f, 1f, 1f, 0f),
			new Color(1f, 1f, 1f, 0f),
			new Color(1f, 1f, 1f, 0f),
			new Color(1f, 1f, 1f, 0f),
			new Color(1f, 1f, 1f, 0f),
			new Color(1f, 1f, 1f, 0f),
			new Color(1f, 1f, 1f, 0f),
			new Color(1f, 1f, 1f, 0f),
			new Color(1f, 1f, 1f, 0f),
			new Color(1f, 1f, 1f, 0f),
			new Color(1f, 1f, 1f, 0f),
			new Color(1f, 1f, 1f, 0f),
			new Color(1f, 1f, 1f, 0f),
			new Color(1f, 1f, 1f, 0f),
			new Color(1f, 1f, 1f, 1f),
			new Color(1f, 1f, 1f, 1f),
			new Color(1f, 1f, 1f, 1f),
			new Color(1f, 1f, 1f, 0f),
			new Color(1f, 1f, 1f, 1f),
			new Color(1f, 1f, 1f, 1f),
			new Color(1f, 1f, 1f, 1f),
			new Color(1f, 1f, 1f, 0f),
			new Color(1f, 1f, 1f, 1f),
			new Color(1f, 1f, 1f, 0f),
			new Color(1f, 1f, 1f, 1f),
			new Color(1f, 1f, 1f, 0f),
			new Color(1f, 1f, 1f, 0f),
			new Color(1f, 1f, 1f, 0f),
			new Color(1f, 1f, 1f, 0f),
			new Color(1f, 1f, 1f, 0f),
			new Color(1f, 1f, 1f, 0f),
			new Color(1f, 1f, 1f, 0f),
			new Color(1f, 1f, 1f, 0f),
			new Color(1f, 1f, 1f, 0f),
			new Color(1f, 1f, 1f, 0f),
			new Color(1f, 1f, 1f, 0f),
			new Color(1f, 1f, 1f, 0f),
			new Color(1f, 1f, 1f, 0f),
			new Color(1f, 1f, 1f, 0f),
			new Color(1f, 1f, 1f, 0f),
			new Color(1f, 1f, 1f, 0f),
			new Color(1f, 1f, 1f, 1f),
			new Color(1f, 1f, 1f, 0f),
			new Color(1f, 1f, 1f, 1f),
			new Color(1f, 1f, 1f, 0f),
			new Color(1f, 1f, 1f, 1f),
			new Color(1f, 1f, 1f, 1f),
			new Color(1f, 1f, 1f, 1f),
			new Color(1f, 1f, 1f, 0f),
			new Color(1f, 1f, 1f, 1f),
			new Color(1f, 1f, 1f, 1f),
			new Color(1f, 1f, 1f, 1f),
			new Color(1f, 1f, 1f, 0f),
			new Color(1f, 1f, 1f, 1f),
			new Color(1f, 1f, 1f, 1f),
			new Color(1f, 1f, 1f, 1f),
			new Color(1f, 1f, 1f, 0f),
			new Color(1f, 1f, 1f, 1f),
			new Color(1f, 1f, 1f, 1f),
			new Color(1f, 1f, 1f, 1f),
			new Color(1f, 1f, 1f, 0f),
			new Color(1f, 1f, 1f, 1f),
			new Color(1f, 1f, 1f, 0f),
			new Color(1f, 1f, 1f, 1f),
			new Color(1f, 1f, 1f, 0f),
			new Color(1f, 1f, 1f, 0f),
			new Color(1f, 1f, 1f, 0f),
			new Color(1f, 1f, 1f, 0f),
			new Color(1f, 1f, 1f, 0f),
			new Color(1f, 1f, 1f, 0f),
			new Color(1f, 1f, 1f, 0f),
			new Color(1f, 1f, 1f, 0f),
			new Color(1f, 1f, 1f, 0f),
			new Color(1f, 1f, 1f, 0f),
			new Color(1f, 1f, 1f, 0f),
			new Color(1f, 1f, 1f, 0f),
			new Color(1f, 1f, 1f, 0f),
			new Color(1f, 1f, 1f, 0f),
			new Color(1f, 1f, 1f, 0f),
			new Color(1f, 1f, 1f, 0f),
			new Color(1f, 1f, 1f, 0f),
			new Color(1f, 1f, 1f, 1f),
			new Color(1f, 1f, 1f, 0f),
			new Color(1f, 1f, 1f, 0f),
			new Color(1f, 1f, 1f, 1f),
			new Color(1f, 1f, 1f, 0f),
			new Color(1f, 1f, 1f, 0f),
			new Color(1f, 1f, 1f, 0f),
			new Color(1f, 1f, 1f, 0f),
			new Color(1f, 1f, 1f, 0f),
			new Color(1f, 1f, 1f, 0f),
			new Color(1f, 1f, 1f, 0f),
			new Color(1f, 1f, 1f, 0f),
			new Color(1f, 1f, 1f, 0f),
			new Color(1f, 1f, 1f, 0f),
			new Color(1f, 1f, 1f, 0f),
			new Color(1f, 1f, 1f, 0f),
			new Color(1f, 1f, 1f, 0f),
			new Color(1f, 1f, 1f, 0f),
			new Color(1f, 1f, 1f, 0f),
			new Color(1f, 1f, 1f, 0f),
			new Color(1f, 1f, 1f, 0f),
			new Color(1f, 1f, 1f, 0f),
			new Color(1f, 1f, 1f, 0f),
			new Color(1f, 1f, 1f, 0f),
			new Color(1f, 1f, 1f, 0f),
			new Color(1f, 1f, 1f, 0f),
			new Color(1f, 1f, 1f, 0f),
			new Color(1f, 1f, 1f, 0f),
			new Color(1f, 1f, 1f, 0f),
			new Color(1f, 1f, 1f, 0f),
			new Color(1f, 1f, 1f, 0f),
			new Color(1f, 1f, 1f, 0f),
			new Color(1f, 1f, 1f, 0f),
			new Color(1f, 1f, 1f, 0f),
			new Color(1f, 1f, 1f, 0f),
			new Color(1f, 1f, 1f, 0f),
			new Color(1f, 1f, 1f, 0f),
			new Color(1f, 1f, 1f, 0f),
			new Color(1f, 1f, 1f, 0f),
			new Color(1f, 1f, 1f, 0f),
			new Color(1f, 1f, 1f, 0f),
			new Color(1f, 1f, 1f, 0f),
			new Color(1f, 1f, 1f, 0f),
			new Color(1f, 1f, 1f, 0f),
			new Color(1f, 1f, 1f, 0f),
			new Color(1f, 1f, 1f, 0f),
			new Color(1f, 1f, 1f, 0f),
			new Color(1f, 1f, 1f, 0f),
			new Color(1f, 1f, 1f, 0f),
			new Color(1f, 1f, 1f, 0f),
			new Color(1f, 1f, 1f, 0f),
			new Color(1f, 1f, 1f, 0f),
			new Color(1f, 1f, 1f, 0f),
			new Color(1f, 1f, 1f, 0f),
			new Color(1f, 1f, 1f, 0f),
			new Color(1f, 1f, 1f, 0f),
			new Color(1f, 1f, 1f, 0f),
			new Color(1f, 1f, 1f, 0f),
			new Color(1f, 1f, 1f, 0f),
			new Color(1f, 1f, 1f, 0f),
			new Color(1f, 1f, 1f, 0f),
			new Color(1f, 1f, 1f, 0f),
			new Color(1f, 1f, 1f, 0f),
			new Color(1f, 1f, 1f, 0f),
			new Color(1f, 1f, 1f, 0f),
			new Color(1f, 1f, 1f, 0f),
			new Color(1f, 1f, 1f, 0f),
			new Color(1f, 1f, 1f, 0f),
			new Color(1f, 1f, 1f, 0f),
			new Color(1f, 1f, 1f, 1f),
			new Color(1f, 1f, 1f, 0f),
			new Color(1f, 1f, 1f, 0f),
			new Color(1f, 1f, 1f, 0f),
			new Color(1f, 1f, 1f, 0f),
			new Color(1f, 1f, 1f, 0f),
			new Color(1f, 1f, 1f, 0f),
			new Color(1f, 1f, 1f, 0f),
			new Color(1f, 1f, 1f, 0f),
			new Color(1f, 1f, 1f, 0f),
			new Color(1f, 1f, 1f, 0f),
			new Color(1f, 1f, 1f, 0f)
		};

		private static AudioClip audioClip;

		private static AudioSource audioSource;

		private static Texture2D graphTexture;

		private static int graphHeight = 100;

		private static int m_FpsAccumulator = 0;

		private static float r_lastRealTime = 0f;

		private static float m_FpsNextPeriod = 0f;

		private static int m_CurrentFps;

		private static int[,] textOverlayMask;

		private static float[,] dtHistory;

		private static int[] gcHistory;

		private static int i;

		private static int j;

		private static int x;

		private static int y;

		private static float val;

		private static Color color;

		private static Color32 color32;

		private static float maxFrame = 0f;

		private static float yMulti;

		private static float beforeRender;

		private static float[] fpsVals = new float[3];

		private static float x1;

		private static float x2;

		private static float y1;

		private static float y2;

		private static float xOff;

		private static float yOff;

		private static float yGUI;

		private static int[] lineY = new int[3] { 25, 50, 99 };

		private static int[] lineY2 = new int[3] { 21, 46, 91 };

		private static int[] keyOffX = new int[3] { 61, 34, 1 };

		private static string[] splitMb;

		private static int first;

		private static int second;

		private static float lowestDt = 10000f;

		private static float highestDt;

		private static float totalDt;

		private static int totalFrames = 0;

		private static float totalGPUTime = 0f;

		private static float totalCPUTime = 0f;

		private static float totalOtherTime = 0f;

		private static float totalTimeElapsed = 0f;

		private static float totalSeconds;

		private static float renderSeconds;

		private static float lateSeconds;

		private static float dt;

		private static int frameCount;

		private static int frameIter = 1;

		private static float eTotalSeconds;

		private static int lastCollectionCount = -1;

		private static float mem;

		private static Color[] fpsColors;

		private static Color[] fpsColorsTo;

		private static Color lineColor = new Color(1f, 1f, 1f, 0.5f);

		private static Color darkenedBack = new Color(0f, 0f, 0f, 0.5f);

		private static Color darkenedBackWhole = new Color(0f, 0f, 0f, 0.5f);

		private static Color32[] colorsWrite;

		private static Rect graphSizeGUI;

		private static Stopwatch stopWatch;

		private static float lastElapsed;

		private static float fps;

		private static int graphSizeMin;

		private static FPSGraphViewMode viewMode = FPSGraphViewMode.graphing;

		private static int xExtern;

		private static int yExtern;

		private static int startAt;

		private static int yOffset;

		private static int xLength;

		private static int k;

		private static int z;

		private bool hasFormated;

		private Rect wRect;

		private GUIStyle backupLabel;

		private GUIStyle backupButton;

		private GUIStyle h1;

		private GUIStyle h2;

		private GUIStyle h3;

		private GUIStyle guiButton;

		private GUIStyle graphTitles;

		private Vector2[] circleGraphLabels;

		private float w;

		private float h;

		public void CreateLineMaterial()
		{
			mat = new Material(Shader.Find("GUI/Text Shader"));
		}

		public void copyFrom(FPSGraphC from)
		{
			switchToMainCamera = from.switchToMainCamera;
			showPerformanceOnClick = from.showPerformanceOnClick;
			showFPSNumber = from.showFPSNumber;
			audioFeedback = from.audioFeedback;
			audioFeedbackVolume = from.audioFeedbackVolume;
			graphMultiply = from.graphMultiply;
			graphPositioning = from.graphPositioning;
			graphPosition = from.graphPosition;
			frameHistoryLength = from.frameHistoryLength;
			CpuColor = from.CpuColor;
			RenderColor = from.RenderColor;
			OtherColor = from.OtherColor;
			useMinFPS = from.useMinFPS;
			minFPS = from.minFPS;
		}

		private void checkIfCurrentCamera()
		{
			if (switchToMainCamera)
			{
				Camera camera = ((!(Camera.current != null)) ? Camera.main : Camera.current);
				if (camera != null && camera.gameObject != base.gameObject && camera.name.IndexOf("SceneCamera") < 0)
				{
					switchCamera(camera);
				}
			}
		}

		private void switchCamera(Camera newCam)
		{
			audioSource.Stop();
			audioSource.enabled = false;
			UnityEngine.Object.Destroy(audioSource);
			FPSGraphC fPSGraphC = newCam.gameObject.AddComponent<FPSGraphC>();
			fPSGraphC.initAudio();
			fPSGraphC.copyFrom(this);
			audioFeedback = false;
			UnityEngine.Object.Destroy(this);
		}

		private void Awake()
		{
			if (base.gameObject.GetComponent<Camera>() == null)
			{
				UnityEngine.Debug.LogWarning("FPS Graph needs to be attached to a Camera object");
			}
			CreateLineMaterial();
			fpsColors = new Color[3] { RenderColor, CpuColor, OtherColor };
			fpsColorsTo = new Color[3]
			{
				fpsColors[0] * 0.7f,
				fpsColors[1] * 0.7f,
				fpsColors[2] * 0.7f
			};
		}

		private void Start()
		{
			m_FpsNextPeriod = Time.realtimeSinceStartup + 0.5f;
			r_lastRealTime = Time.realtimeSinceStartup;
			graphSizeMin = ((frameHistoryLength <= 95) ? 95 : frameHistoryLength);
			textOverlayMask = new int[graphHeight, graphSizeMin];
			reset();
			graphTexture = new Texture2D(graphSizeMin, 7, TextureFormat.ARGB32, false, false);
			colorsWrite = new Color32[graphTexture.width * 7];
			graphTexture.filterMode = FilterMode.Point;
			graphSizeGUI = new Rect(0f, 0f, graphTexture.width * graphMultiply, graphTexture.height * graphMultiply);
			addFPSAt(14, 23);
			addFPSAt(14, 48);
			addFPSAt(14, 93);
			if (showFPSNumber)
			{
				addFPSAt(14, 0);
			}
			for (int i = 0; i < graphTexture.width; i++)
			{
				for (int j = 0; j < 7; j++)
				{
					if (i < 95 && j < 5)
					{
						color = graphKeys[j * 95 + i];
					}
					else
					{
						color.a = 0f;
					}
					graphTexture.SetPixel(i, j, color);
					colorsWrite[j * graphTexture.width + i] = color;
				}
			}
			graphTexture.Apply();
			if (audioFeedback)
			{
				initAudio();
			}
		}

		private void reset()
		{
			dtHistory = new float[3, frameHistoryLength];
			gcHistory = new int[frameHistoryLength];
			stopWatch = new Stopwatch();
			stopWatch.Start();
			lowestDt = 10000f;
			highestDt = 0f;
			totalDt = 0f;
			totalFrames = 0;
			totalGPUTime = 0f;
			totalCPUTime = 0f;
			totalOtherTime = 0f;
			totalTimeElapsed = 0f;
			frameIter = 0;
			frameCount = 1;
		}

		public void initAudio()
		{
			AnimationCurve volume = AnimationCurve.Linear(0f, 1f, 1f, 1f);
			AnimationCurve frequency = new AnimationCurve(new Keyframe(0f, 0.003f, 0f, 0f), new Keyframe(1f, 0.003f, 0f, 0f));
			audioClip = LeanAudio.createAudio(volume, frequency);
			audioSource = base.gameObject.AddComponent<AudioSource>();
			audioSource.loop = true;
			audioSource.clip = audioClip;
		}

		private void addFPSAt(int startX, int startY)
		{
			yExtern = startY;
			for (int i = 0; i < 4; i++)
			{
				xExtern = startX;
				yOffset = i * 11;
				for (int j = 0; j < 11; j++)
				{
					textOverlayMask[yExtern, xExtern] = fpsBits[yOffset + j];
					xExtern++;
				}
				yExtern++;
			}
		}

		private void addNumberAt(int startX, int startY, int num, bool isLeading)
		{
			if (isLeading && num == 0)
			{
				num = -1;
			}
			startAt = num * 4;
			xLength = startAt + 3;
			yExtern = startY;
			for (z = 0; z < 5; z++)
			{
				xExtern = startX;
				yOffset = z * 39;
				for (k = startAt; k < xLength; k++)
				{
					if (num != -1 && numberBits[yOffset + k] == 1)
					{
						x1 = (float)(xExtern * graphMultiply) + xOff;
						y1 = (float)(yExtern * graphMultiply) + yOff;
						GL.Vertex3(x1, y1, 0f);
						GL.Vertex3(x1, y1 + (float)(1 * graphMultiply), 0f);
						GL.Vertex3(x1 + (float)(1 * graphMultiply), y1 + (float)(1 * graphMultiply), 0f);
						GL.Vertex3(x1 + (float)(1 * graphMultiply), y1, 0f);
					}
					xExtern++;
				}
				yExtern++;
			}
		}

		private void addPeriodAt(int startX, int startY)
		{
			x1 = (float)(startX * graphMultiply) + xOff;
			x2 = (float)((startX + 1) * graphMultiply) + xOff;
			y1 = (float)(startY * graphMultiply) + yOff;
			y2 = (float)((startY - 1) * graphMultiply) + yOff;
			GL.Vertex3(x1, y1, 0f);
			GL.Vertex3(x1, y2, 0f);
			GL.Vertex3(x2, y2, 0f);
			GL.Vertex3(x2, y1, 0f);
		}

		private void Update()
		{
			if (viewMode != FPSGraphViewMode.graphing)
			{
				return;
			}
			lastElapsed = (float)stopWatch.Elapsed.TotalSeconds;
			float num = Time.realtimeSinceStartup - r_lastRealTime;
			float num2 = (int)(1f / num);
			dt = num;
			if (frameCount > 6)
			{
				dtHistory[0, frameIter] = dt;
			}
			if (dt < lowestDt)
			{
				lowestDt = dt;
			}
			else if (dt > highestDt)
			{
				highestDt = dt;
			}
			m_FpsAccumulator++;
			if (Time.realtimeSinceStartup > m_FpsNextPeriod)
			{
				m_CurrentFps = (int)((float)m_FpsAccumulator / 0.5f);
				m_CurrentFps = (int)num2;
				m_FpsAccumulator = 0;
				m_FpsNextPeriod += 0.5f;
			}
			r_lastRealTime = Time.realtimeSinceStartup;
			totalGPUTime += dtHistory[0, frameIter] - dtHistory[1, frameIter];
			totalCPUTime += dtHistory[1, frameIter] - dtHistory[2, frameIter];
			totalOtherTime += dtHistory[2, frameIter];
			if (lastCollectionCount != GC.CollectionCount(0))
			{
				gcHistory[frameIter] = 1;
				lastCollectionCount = GC.CollectionCount(0);
			}
			totalDt += dt;
			totalFrames++;
			frameIter++;
			if (audioFeedback && frameCount > 6)
			{
				if (audioClip == null)
				{
					initAudio();
				}
				if (!audioSource.isPlaying)
				{
					audioSource.Play();
				}
			}
			else if ((bool)audioSource && audioSource.isPlaying)
			{
				audioSource.Stop();
			}
			if ((bool)audioClip)
			{
				audioSource.pitch = Mathf.Clamp(dt * 90f - 0.7f, 0.1f, 50f);
				audioSource.volume = audioFeedbackVolume;
			}
			if (frameIter >= frameHistoryLength)
			{
				frameIter = 0;
			}
			beforeRender = (float)stopWatch.Elapsed.TotalSeconds;
			frameCount++;
		}

		private void LateUpdate()
		{
			eTotalSeconds = (float)stopWatch.Elapsed.TotalSeconds;
			dt = eTotalSeconds - beforeRender;
			if (frameCount > 6)
			{
				dtHistory[2, frameIter] = dt;
			}
			beforeRender = eTotalSeconds;
		}

		private IEnumerator OnPostRender()
		{
			if (viewMode == FPSGraphViewMode.graphing)
			{
				yield return new WaitForEndOfFrame();
			}
			GL.PushMatrix();
			mat.SetPass(0);
			GL.LoadPixelMatrix();
			GL.Begin(7);
			if (viewMode == FPSGraphViewMode.graphing)
			{
				if (graphPositioning == GraphPositioning.TopLeft || graphPositioning == GraphPositioning.BottomLeft)
				{
					xOff = graphPosition.x;
				}
				else
				{
					xOff = w - (float)(frameHistoryLength * graphMultiply) - graphPosition.x;
				}
				if (graphPositioning == GraphPositioning.TopLeft || graphPositioning == GraphPositioning.TopRight)
				{
					yOff = h - ((float)(100 * graphMultiply) + graphPosition.y);
				}
				else
				{
					yOff = (float)(8 * graphMultiply) + graphPosition.y;
				}
				GL.Color(darkenedBackWhole);
				GL.Vertex3(xOff, yOff - (float)(8 * graphMultiply), 0f);
				GL.Vertex3(xOff, (float)(100 * graphMultiply) + yOff, 0f);
				GL.Vertex3((float)(graphSizeMin * graphMultiply) + xOff, 100f * (float)graphMultiply + yOff, 0f);
				GL.Vertex3((float)(graphSizeMin * graphMultiply) + xOff, yOff - (float)(8 * graphMultiply), 0f);
				maxFrame = 0f;
				FPSGraphC.x = 0;
				while (FPSGraphC.x < frameHistoryLength)
				{
					totalSeconds = dtHistory[0, FPSGraphC.x];
					if (totalSeconds > maxFrame)
					{
						maxFrame = totalSeconds;
					}
					totalSeconds *= yMulti;
					fpsVals[0] = totalSeconds;
					renderSeconds = dtHistory[1, FPSGraphC.x];
					renderSeconds *= yMulti;
					fpsVals[1] = renderSeconds;
					lateSeconds = dtHistory[2, FPSGraphC.x];
					lateSeconds *= yMulti;
					fpsVals[2] = lateSeconds;
					i = FPSGraphC.x - frameIter - 1;
					if (i < 0)
					{
						i = frameHistoryLength + i;
					}
					x1 = (float)(i * graphMultiply) + xOff;
					x2 = (float)((i + 1) * graphMultiply) + xOff;
					for (j = 0; j < fpsVals.Length; j++)
					{
						y1 = ((j >= fpsVals.Length - 1) ? yOff : (fpsVals[j + 1] * (float)graphMultiply + yOff));
						y2 = fpsVals[j] * (float)graphMultiply + yOff;
						GL.Color(fpsColorsTo[j]);
						GL.Vertex3(x1, y1, 0f);
						GL.Vertex3(x2, y1, 0f);
						GL.Color(fpsColors[j]);
						GL.Vertex3(x2, y2, 0f);
						GL.Vertex3(x1, y2, 0f);
					}
					if (gcHistory[FPSGraphC.x] == 1)
					{
						y1 = (float)(0 * graphMultiply) + yOff;
						y2 = (float)(-2 * graphMultiply) + yOff;
						GL.Color(Color.red);
						GL.Vertex3(x1, y1, 0f);
						GL.Vertex3(x2, y1, 0f);
						GL.Vertex3(x2, y2, 0f);
						GL.Vertex3(x1, y2, 0f);
					}
					FPSGraphC.x++;
				}
				if (!useMinFPS)
				{
					if (maxFrame < 1f / 120f)
					{
						maxFrame = 1f / 120f;
					}
					else if (maxFrame < 1f / 60f)
					{
						maxFrame = 1f / 60f;
					}
					else if (maxFrame < 1f / 30f)
					{
						maxFrame = 1f / 30f;
					}
					else if (maxFrame < 1f / 15f)
					{
						maxFrame = 1f / 15f;
					}
					else if (maxFrame < 0.1f)
					{
						maxFrame = 0.1f;
					}
					else if (maxFrame < 0.2f)
					{
						maxFrame = 0.2f;
					}
					yMulti = (float)graphHeight / maxFrame;
				}
				else
				{
					maxFrame = 1f / (float)minFPS;
					yMulti = (float)graphHeight / maxFrame;
				}
				GL.Color(lineColor);
				x1 = (float)(28 * graphMultiply) + xOff;
				x2 = (float)(graphSizeMin * graphMultiply) + xOff;
				for (i = 0; i < lineY.Length; i++)
				{
					y1 = (float)(lineY[i] * graphMultiply) + yOff;
					y2 = (float)((lineY[i] + 1) * graphMultiply) + yOff;
					GL.Vertex3(x1, y1, 0f);
					GL.Vertex3(x1, y2, 0f);
					GL.Vertex3(x2, y2, 0f);
					GL.Vertex3(x2, y1, 0f);
				}
				GL.Color(darkenedBack);
				x2 = (float)(27 * graphMultiply) + xOff;
				for (i = 0; i < lineY.Length; i++)
				{
					y1 = (float)(lineY2[i] * graphMultiply) + yOff;
					y2 = (float)((lineY2[i] + 9) * graphMultiply) + yOff;
					GL.Vertex3(xOff, y1, 0f);
					GL.Vertex3(xOff, y2, 0f);
					GL.Vertex3(x2, y2, 0f);
					GL.Vertex3(x2, y1, 0f);
				}
				for (i = 0; i < keyOffX.Length; i++)
				{
					x1 = (float)(keyOffX[i] * graphMultiply) + xOff + (float)(1 * graphMultiply);
					x2 = (float)((keyOffX[i] + 4) * graphMultiply) + xOff + (float)(1 * graphMultiply);
					y1 = (float)(5 * graphMultiply) + yOff - (float)(9 * graphMultiply);
					y2 = (float)(1 * graphMultiply) + yOff - (float)(9 * graphMultiply);
					GL.Color(fpsColorsTo[i]);
					GL.Vertex3(x1, y1, 0f);
					GL.Vertex3(x1, y2, 0f);
					GL.Vertex3(x2, y2, 0f);
					GL.Vertex3(x2, y1, 0f);
				}
				for (i = 0; i < keyOffX.Length; i++)
				{
					x1 = (float)(keyOffX[i] * graphMultiply) + xOff;
					x2 = (float)((keyOffX[i] + 4) * graphMultiply) + xOff;
					y1 = (float)(5 * graphMultiply) + yOff - (float)(8 * graphMultiply);
					y2 = (float)(1 * graphMultiply) + yOff - (float)(8 * graphMultiply);
					GL.Color(fpsColors[i]);
					GL.Vertex3(x1, y1, 0f);
					GL.Vertex3(x1, y2, 0f);
					GL.Vertex3(x2, y2, 0f);
					GL.Vertex3(x2, y1, 0f);
				}
				GL.Color(Color.white);
				FPSGraphC.x = 0;
				while (FPSGraphC.x < graphTexture.width)
				{
					FPSGraphC.y = 0;
					while (FPSGraphC.y < graphHeight)
					{
						if (textOverlayMask[FPSGraphC.y, FPSGraphC.x] == 1)
						{
							x1 = (float)(FPSGraphC.x * graphMultiply) + xOff;
							x2 = (float)(FPSGraphC.x * graphMultiply + 1 * graphMultiply) + xOff;
							y1 = (float)(FPSGraphC.y * graphMultiply) + yOff;
							y2 = (float)(FPSGraphC.y * graphMultiply + 1 * graphMultiply) + yOff;
							GL.Vertex3(x1, y1, 0f);
							GL.Vertex3(x1, y2, 0f);
							GL.Vertex3(x2, y2, 0f);
							GL.Vertex3(x2, y1, 0f);
						}
						FPSGraphC.y++;
					}
					FPSGraphC.x++;
				}
				FPSGraphC.x = 0;
				while (FPSGraphC.x < 9)
				{
					FPSGraphC.y = 0;
					while (FPSGraphC.y < 4)
					{
						if (mbBits[FPSGraphC.y * 9 + FPSGraphC.x] == 1)
						{
							x1 = (float)(FPSGraphC.x * graphMultiply) + xOff + (float)(111 * graphMultiply);
							x2 = (float)(FPSGraphC.x * graphMultiply + 1 * graphMultiply) + xOff + (float)(111 * graphMultiply);
							y1 = (float)(FPSGraphC.y * graphMultiply) + yOff + (float)(-7 * graphMultiply);
							y2 = (float)(FPSGraphC.y * graphMultiply + 1 * graphMultiply) + yOff + (float)(-7 * graphMultiply);
							GL.Vertex3(x1, y1, 0f);
							GL.Vertex3(x1, y2, 0f);
							GL.Vertex3(x2, y2, 0f);
							GL.Vertex3(x2, y1, 0f);
						}
						FPSGraphC.y++;
					}
					FPSGraphC.x++;
				}
				if (maxFrame > 0f)
				{
					fps = Mathf.Round(1f / maxFrame);
					if (showFPSNumber)
					{
						addNumberAt(1, 0, m_CurrentFps / 100 % 10, true);
						addNumberAt(5, 0, (int)((double)m_CurrentFps / 10.0 % 10.0), false);
						addNumberAt(9, 0, m_CurrentFps % 10, false);
					}
					addNumberAt(1, 93, (int)(fps / 100f % 10f), true);
					addNumberAt(5, 93, (int)((double)fps / 10.0 % 10.0), true);
					addNumberAt(9, 93, (int)(fps % 10f), false);
					fps *= 2f;
					addNumberAt(1, 48, (int)(fps / 100f % 10f), true);
					addNumberAt(5, 48, (int)(fps / 10f % 10f), true);
					addNumberAt(9, 48, (int)(fps % 10f), false);
					fps *= 1.5f;
					addNumberAt(1, 23, (int)(fps / 100f % 10f), true);
					addNumberAt(5, 23, (int)(fps / 10f % 10f), true);
					addNumberAt(9, 23, (int)(fps % 10f), false);
					mem = (float)UnityEngine.Profiling.Profiler.GetTotalAllocatedMemory() / 1000000f;
					if ((double)mem < 1.0)
					{
						splitMb = mem.ToString("F2").Split("."[0]);
						if (splitMb[1][0] == "0"[0])
						{
							first = 0;
							second = int.Parse(splitMb[1]);
						}
						else
						{
							first = int.Parse(splitMb[1]);
							second = first % 10;
							first = first / 10 % 10;
						}
						addPeriodAt(100, -6);
						addNumberAt(102, -7, first, false);
						addNumberAt(106, -7, second, false);
					}
					else if (mem < 100f)
					{
						splitMb = mem.ToString("F1").Split("."[0]);
						first = int.Parse(splitMb[0]);
						if (first >= 10)
						{
							addNumberAt(96, -7, first % 100 / 10, false);
						}
						addNumberAt(100, -7, first % 10, false);
						addPeriodAt(104, -6);
						addNumberAt(106, -7, int.Parse(splitMb[1]), false);
					}
					else
					{
						first = (int)mem;
						addNumberAt(96, -7, first / 100, false);
						addNumberAt(100, -7, first % 100 / 10, false);
						addNumberAt(104, -7, first % 10, false);
					}
				}
				yGUI = ((graphPositioning != GraphPositioning.TopLeft && graphPositioning != GraphPositioning.TopRight) ? (h - ((float)(graphMultiply * 8) + graphPosition.y)) : ((float)(graphMultiply * 100) + graphPosition.y));
				FPSGraphC.x = 0;
				while (FPSGraphC.x < 95)
				{
					FPSGraphC.y = 0;
					while (FPSGraphC.y < 7)
					{
						if (FPSGraphC.x < 95 && FPSGraphC.y < 5)
						{
							color = graphKeys[FPSGraphC.y * 95 + FPSGraphC.x];
						}
						else
						{
							color.a = 0f;
						}
						if (color.a > 0f)
						{
							addPeriodAt(FPSGraphC.x, FPSGraphC.y - 6);
						}
						FPSGraphC.y++;
					}
					FPSGraphC.x++;
				}
				GL.End();
				GL.PopMatrix();
			}
			else
			{
				if (circleGraphLabels == null)
				{
					circleGraphLabels = new Vector2[3];
				}
				Rect sRect = new Rect(w * 0.05f, h * 0.05f, w * 0.9f, h * 0.9f);
				GL.Color(new Color(0f, 0f, 0f, 0.8f));
				GL.Vertex3(sRect.x, sRect.y, 0f);
				GL.Vertex3(sRect.x + sRect.width, sRect.y, 0f);
				GL.Vertex3(sRect.x + sRect.width, sRect.y + sRect.height, 0f);
				GL.Vertex3(sRect.x, sRect.y + sRect.height, 0f);
				if (viewMode == FPSGraphViewMode.totalperformance)
				{
					float totalTimes = totalCPUTime + totalGPUTime + totalOtherTime;
					float[] ratiosWidth = new float[3]
					{
						totalGPUTime / totalTimes,
						totalCPUTime / totalTimes,
						totalOtherTime / totalTimes
					};
					float[] ratios = new float[3]
					{
						ratiosWidth[0],
						ratiosWidth[0] + ratiosWidth[1],
						1f
					};
					float length = w * 0.15f;
					float angle = 0f;
					float angle_stepsize = (float)Math.PI / 120f;
					Vector2 center = new Vector2(w * 0.7f, h * 0.5f);
					int colorIter = 0;
					float colorIterRatio = 0f;
					for (colorIter = 0; colorIter < 3; colorIter++)
					{
						float centerAngle = (ratios[colorIter] - ratiosWidth[colorIter] * 0.5f) * ((float)Math.PI * 2f);
						float x = length * 0.3f * Mathf.Cos(centerAngle);
						x = ((!(x < 0f)) ? x : (x + x));
						x = center.x + x;
						float y = center.y + length * 0.5f * Mathf.Sin(centerAngle) + 0.02f * h;
						circleGraphLabels[colorIter] = new Vector2(x, (float)Screen.height - y);
					}
					colorIter = 0;
					while (angle < (float)Math.PI * 2f)
					{
						float ratio = angle / ((float)Math.PI * 2f);
						if (ratio > ratios[colorIter])
						{
							colorIter++;
							colorIterRatio = 0f;
						}
						else
						{
							colorIterRatio += angle_stepsize / ((float)Math.PI * 2f);
						}
						Color diff = fpsColors[colorIter] - fpsColors[colorIter] * 0.4f;
						float colorRatio = colorIterRatio / ratiosWidth[colorIter];
						GL.Color(fpsColors[colorIter] * 0.85f + diff * colorRatio);
						float x = center.x + length * Mathf.Cos(angle);
						float y = center.y + length * Mathf.Sin(angle);
						angle += angle_stepsize;
						GL.Vertex3(center.x, center.y, 0f);
						GL.Vertex3(x, y, 0f);
						x = center.x + length * Mathf.Cos(angle);
						y = center.y + length * Mathf.Sin(angle);
						GL.Vertex3(x, y, 0f);
						GL.Vertex3(center.x, center.y, 0f);
					}
				}
				sRect = new Rect(w * 0.375f, h * 0.08f, w * 0.25f, h * 0.11f);
				GL.Color(fpsColorsTo[1]);
				GL.Vertex3(sRect.x, sRect.y, 0f);
				GL.Vertex3(sRect.x + sRect.width, sRect.y, 0f);
				GL.Color(fpsColors[1]);
				GL.Vertex3(sRect.x + sRect.width, sRect.y + sRect.height, 0f);
				GL.Vertex3(sRect.x, sRect.y + sRect.height, 0f);
				float xStart = ((viewMode != FPSGraphViewMode.assetbreakdown) ? (0.5f * w) : (w * 0.05f));
				sRect = new Rect(xStart, h * 0.84f, w * 0.45f, h * 0.11f);
				GL.Color(fpsColorsTo[1]);
				GL.Vertex3(sRect.x, sRect.y, 0f);
				GL.Vertex3(sRect.x + sRect.width, sRect.y, 0f);
				GL.Color(fpsColors[1]);
				GL.Vertex3(sRect.x + sRect.width, sRect.y + sRect.height, 0f);
				GL.Vertex3(sRect.x, sRect.y + sRect.height, 0f);
				GL.End();
				GL.PopMatrix();
			}
			dt = (float)stopWatch.Elapsed.TotalSeconds - beforeRender;
			if (frameCount > 6)
			{
				dtHistory[1, frameIter] = dt;
			}
			eTotalSeconds = (float)stopWatch.Elapsed.TotalSeconds;
			dt = eTotalSeconds - lastElapsed;
		}

		private IEnumerator OnEndOfFrame()
		{
			yield return new WaitForEndOfFrame();
			dt = (float)stopWatch.Elapsed.TotalSeconds - beforeRender;
			dtHistory[1, frameIter] = dt;
			eTotalSeconds = (float)stopWatch.Elapsed.TotalSeconds;
			dt = eTotalSeconds - lastElapsed;
		}

		private void format()
		{
			if (!hasFormated)
			{
				hasFormated = true;
				h1 = GUI.skin.GetStyle("Label");
				backupLabel = new GUIStyle(h1);
				backupButton = new GUIStyle(GUI.skin.GetStyle("Button"));
				h1.alignment = TextAnchor.UpperLeft;
				h1.fontSize = (int)((float)Screen.height * 0.08f);
				h2 = new GUIStyle(h1);
				h2.fontSize = (int)((float)Screen.height * 0.05f);
				h3 = new GUIStyle(h1);
				h3.fontSize = (int)((float)Screen.height * 0.037f);
				graphTitles = new GUIStyle(h1);
				graphTitles.fontSize = (int)((float)Screen.height * 0.037f);
				guiButton = new GUIStyle(h1);
				guiButton.normal.background = null;
			}
		}

		private void OnGUI()
		{
			w = Screen.width;
			h = Screen.height;
			if (viewMode != FPSGraphViewMode.graphing)
			{
				GUI.skin.button = guiButton;
				if (GUI.Button(new Rect(w * 0.05f, h * 0.05f, w * 0.45f, h * 0.15f), string.Empty))
				{
					viewMode = FPSGraphViewMode.totalperformance;
				}
				if (GUI.Button(new Rect(w * 0.5f, h * 0.05f, w * 0.45f, h * 0.15f), string.Empty))
				{
					viewMode = FPSGraphViewMode.assetbreakdown;
				}
				if (GUI.Button(new Rect(w * 0.3f, h * 0.8f, w * 0.4f, h * 0.15f), string.Empty))
				{
					reset();
					viewMode = FPSGraphViewMode.graphing;
				}
				format();
				Color color = GUI.color;
				GUI.color = Color.black;
				Rect rect = new Rect(w * 0.05f, h * 0.05f, w * 0.9f, h * 0.9f);
				GUI.color = Color.black;
				GUI.color = Color.white;
				GUI.skin.label = h2;
				GUI.Label(new Rect(w * 0.1f, h * 0.07f, w, h * 0.2f), "Performance Results");
				GUI.Label(new Rect(w * 0.62f, h * 0.07f, w, h * 0.2f), "Assets Used");
				if (viewMode == FPSGraphViewMode.totalperformance)
				{
					GUI.skin.label = h2;
					GUI.Label(new Rect(w * 0.1f, h * 0.2f, w, h * 0.2f), "Score:");
					GUI.skin.label = h1;
					GUI.Label(new Rect(w * 0.1f, h * 0.27f, w, h * 0.2f), (totalDt * 1000f).ToString("n0") + "ms");
					GUI.skin.label = h2;
					GUI.Label(new Rect(w * 0.1f, h * 0.38f, w, h * 0.2f), "Time Elapsed:");
					GUI.skin.label = h1;
					GUI.Label(new Rect(w * 0.1f, h * 0.43f, w, h * 0.2f), totalTimeElapsed.ToString("F1") + "s");
					GUI.skin.label = h3;
					float num = totalDt / (float)totalFrames;
					string[] array = new string[3]
					{
						"lowest: " + (1f / highestDt).ToString("n0") + "fps",
						"highest: " + (1f / lowestDt).ToString("n0") + "fps",
						"avg: " + (1f / num).ToString("n0") + "fps"
					};
					for (int i = 0; i < array.Length; i++)
					{
						GUI.Label(new Rect(w * 0.1f, h * 0.57f + w * 0.04f * (float)i, w, h * 0.2f), array[i]);
					}
					GUI.color = Color.black;
					GUI.skin.label = graphTitles;
					array = new string[3] { "Render", "CPU", "Other" };
					float[] array2 = new float[3] { 0.12f, 0.12f, 0.12f };
					float num2 = 0.0023f * w;
					int num3 = 0;
					while (circleGraphLabels != null && num3 < circleGraphLabels.Length)
					{
						GUI.color = Color.black;
						GUI.Label(new Rect(circleGraphLabels[num3].x + num2, circleGraphLabels[num3].y + num2, w * array2[num3], h * 0.047f), array[num3]);
						GUI.color = Color.white;
						GUI.Label(new Rect(circleGraphLabels[num3].x, circleGraphLabels[num3].y, w * array2[num3], h * 0.047f), array[num3]);
						num3++;
					}
				}
				else
				{
					GUI.skin.label = h2;
					Type[] array3 = new Type[6]
					{
						typeof(UnityEngine.Object),
						typeof(Texture2D),
						typeof(AudioClip),
						typeof(Mesh),
						typeof(GameObject),
						typeof(Component)
					};
					string[] array4 = new string[6] { "Objects", "Textures", "Meshes", "Materials", "GameObjects", "Components" };
					for (int j = 0; j < array3.Length; j++)
					{
						GUI.Label(new Rect(w * 0.1f, h * 0.2f + w * 0.04f * (float)j, w, h * 0.2f), array4[j] + ": " + Resources.FindObjectsOfTypeAll(array3[j]).Length.ToString("n0"));
					}
				}
				GUI.skin.button = guiButton;
				rect = new Rect(w * 0.435f, h * 0.83f, w * 0.25f, h * 0.11f);
				GUI.skin.label = h2;
				GUI.Label(rect, "Dismiss");
				GUI.skin.label = backupLabel;
				GUI.skin.button = backupButton;
				GUI.color = color;
			}
			if (showPerformanceOnClick && didPressOnGraph() && highestDt > 0f)
			{
				showPerformance();
			}
		}

		public void showPerformance()
		{
			if (viewMode != FPSGraphViewMode.totalperformance)
			{
				totalTimeElapsed = Time.time;
				viewMode = FPSGraphViewMode.totalperformance;
				if ((bool)audioSource)
				{
					audioSource.Stop();
				}
			}
		}

		public bool didPressOnGraph()
		{
			if (Input.touchCount > 0 || Input.GetMouseButtonDown(0))
			{
				Rect rect = new Rect(xOff, yGUI - (float)(100 * graphMultiply), graphSizeGUI.width, 107 * graphMultiply);
				if (Input.touchCount > 0)
				{
					for (int i = 0; i < Input.touchCount; i++)
					{
						if (Input.touches[i].phase == TouchPhase.Ended && checkWithinRect(Input.touches[i].position, rect))
						{
							return true;
						}
					}
				}
				else if (Input.GetMouseButtonDown(0) && checkWithinRect(Input.mousePosition, rect))
				{
					return true;
				}
			}
			return false;
		}

		public static bool checkWithinRect(Vector2 vec2, Rect rect)
		{
			vec2.y = (float)Screen.height - vec2.y;
			return vec2.x > rect.x && vec2.x < rect.x + rect.width && vec2.y > rect.y && vec2.y < rect.y + rect.height;
		}
	}
}
