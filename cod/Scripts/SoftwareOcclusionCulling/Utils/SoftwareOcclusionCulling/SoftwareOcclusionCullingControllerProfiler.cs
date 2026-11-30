using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace Utils.SoftwareOcclusionCulling
{
	internal sealed class SoftwareOcclusionCullingControllerProfiler
	{
		[IsReadOnly]
		public struct Measurement : IDisposable
		{
			private readonly SoftwareOcclusionCullingControllerProfiler _profiler;

			private readonly long _startTimestamp;

			internal Measurement(SoftwareOcclusionCullingControllerProfiler profiler, long startTimestamp)
			{
				_profiler = null;
				_startTimestamp = 0L;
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
			return default(Measurement);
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
}
