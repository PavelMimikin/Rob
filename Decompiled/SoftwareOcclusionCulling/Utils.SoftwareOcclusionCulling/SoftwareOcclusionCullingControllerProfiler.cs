using System;
using System.Collections.Generic;

namespace Utils.SoftwareOcclusionCulling;

internal sealed class SoftwareOcclusionCullingControllerProfiler
{
	public readonly struct Measurement : IDisposable
	{
		private readonly SoftwareOcclusionCullingControllerProfiler _profiler = null;

		private readonly long _startTimestamp = 0L;

		internal Measurement(SoftwareOcclusionCullingControllerProfiler profiler, long startTimestamp)
		{
		}

		public void Dispose()
		{
		}
	}

	private const double _bucketSizeMilliseconds = 0.1;

	private readonly string _name;

	private readonly Dictionary<int, long> _buckets;

	private int _startFrame;

	private int _currentFrame;

	private long _currentFrameTicks;

	private long _profiledFramesCount;

	private bool _started;

	private bool _resultsLogged;

	public SoftwareOcclusionCullingControllerProfiler(string name)
	{
	}

	public void Start()
	{
	}

	public Measurement Measure()
	{
		return default;
	}

	public void LogResults()
	{
	}

	private void RecordDuration(long startTimestamp)
	{
	}

	public void RecordDurationTicks(long durationTicks)
	{
	}

	private void FlushCurrentFrame()
	{
	}

	private void AddFramesToBucket(int bucketId, long framesCount)
	{
	}
}
