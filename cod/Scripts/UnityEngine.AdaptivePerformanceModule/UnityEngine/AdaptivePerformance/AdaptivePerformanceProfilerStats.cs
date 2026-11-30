using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Unity.Profiling;

namespace UnityEngine.AdaptivePerformance
{
	public static class AdaptivePerformanceProfilerStats
	{
		[IsReadOnly]
		public struct CustomProfilerMarker<T> where T : struct
		{
			private readonly ProfilerMarker m_Marker;

			private readonly byte m_Type;

			public CustomProfilerMarker(string name, ProfilerMarkerDataUnit dataUnit)
			{
				//IL_0003: Unknown result type (might be due to invalid IL or missing references)
				//IL_0009: Unknown result type (might be due to invalid IL or missing references)
				//IL_000a: Unknown result type (might be due to invalid IL or missing references)
				m_Marker = default(ProfilerMarker);
				m_Type = 0;
			}

			public void Sample(T value)
			{
			}

			private static byte GetProfilerMarkerDataType()
			{
				return 0;
			}
		}

		public struct ScalerInfo
		{
			public unsafe fixed byte scalerName[320];

			public uint enabled;

			public int overrideLevel;

			public int currentLevel;

			public int maxLevel;

			public float scale;

			public uint applied;
		}

		public static readonly ProfilerCategory AdaptivePerformanceProfilerCategory;

		public static CustomProfilerMarker<float> CurrentCPUMarker;

		public static CustomProfilerMarker<float> AvgCPUMarker;

		public static CustomProfilerMarker<float> CurrentGPUMarker;

		public static CustomProfilerMarker<float> AvgGPUMarker;

		public static CustomProfilerMarker<int> CurrentCPULevelMarker;

		public static CustomProfilerMarker<int> CurrentGPULevelMarker;

		public static CustomProfilerMarker<float> CurrentFrametimeMarker;

		public static CustomProfilerMarker<float> AvgFrametimeMarker;

		public static CustomProfilerMarker<int> WarningLevelMarker;

		public static CustomProfilerMarker<float> TemperatureLevelMarker;

		public static CustomProfilerMarker<float> TemperatureTrendMarker;

		public static CustomProfilerMarker<int> BottleneckMarker;

		public static CustomProfilerMarker<int> PerformanceModeMarker;

		public static readonly Guid kAdaptivePerformanceProfilerModuleGuid;

		public static readonly int kScalerDataTag;

		private static List<ScalerInfo> scalerInfos;

		private static Dictionary<string, int> scalerInfosIndex;

		public static void EmitScalerDataToProfilerStream(string scalerName, bool enabled, int overrideLevel, int currentLevel, float scale, bool applied, int maxLevel)
		{
		}

		public static void FlushScalerDataToProfilerStream()
		{
		}
	}
}
