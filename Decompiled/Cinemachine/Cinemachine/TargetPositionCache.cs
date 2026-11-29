using System.Collections.Generic;
using UnityEngine;

namespace Cinemachine;

internal class TargetPositionCache
{
	public enum Mode
	{
		Disabled,
		Record,
		Playback
	}

	private class CacheCurve
	{
		public struct Item
		{
			public Vector3 Pos;

			public Quaternion Rot;

			public static Item Empty => default;

			public static Item Lerp(Item a, Item b, float t)
			{
				return default;
			}
		}

		public float StartTime;

		public float StepSize;

		private List<Item> m_Cache;

		public int Count => 0;

		public CacheCurve(float startTime, float endTime, float stepSize)
		{
		}

		public void Add(Item item)
		{
		}

		public void AddUntil(Item item, float time, bool isCut)
		{
		}

		public Item Evaluate(float time)
		{
			return default;
		}
	}

	private class CacheEntry
	{
		private struct RecordingItem
		{
			public float Time;

			public bool IsCut;

			public CacheCurve.Item Item;
		}

		public CacheCurve Curve;

		private List<RecordingItem> RawItems;

		public void AddRawItem(float time, bool isCut, Transform target)
		{
		}

		public void CreateCurves()
		{
		}
	}

	public struct TimeRange
	{
		public float Start;

		public float End;

		public bool IsEmpty => false;

		public static TimeRange Empty => default;

		public bool Contains(float time)
		{
			return false;
		}

		public void Include(float time)
		{
		}
	}

	public static bool UseCache;

	public const float CacheStepSize = 1f / 60f;

	private static Mode m_CacheMode;

	public static float CurrentTime;

	public static int CurrentFrame;

	public static bool IsCameraCut;

	private static Dictionary<Transform, CacheEntry> m_Cache;

	private static TimeRange m_CacheTimeRange;

	private const float kWraparoundSlush = 0.1f;

	public static Mode CacheMode
	{
		get
		{
			return Mode.Disabled;
		}
		set
		{
		}
	}

	public static bool IsRecording => false;

	public static bool CurrentPlaybackTimeValid => false;

	public static bool IsEmpty => false;

	public static TimeRange CacheTimeRange => default;

	public static bool HasCurrentTime => false;

	public static void ClearCache()
	{
	}

	private static void CreatePlaybackCurves()
	{
	}

	public static Vector3 GetTargetPosition(Transform target)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		return default;
	}

	public static Quaternion GetTargetRotation(Transform target)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		return default;
	}
}
