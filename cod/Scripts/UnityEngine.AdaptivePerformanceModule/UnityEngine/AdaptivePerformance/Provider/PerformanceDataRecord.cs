using System.Diagnostics;
using System.Runtime.CompilerServices;

namespace UnityEngine.AdaptivePerformance.Provider
{
	public struct PerformanceDataRecord
	{
		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private WarningLevel _003CWarningLevel_003Ek__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private float _003CCpuFrameTime_003Ek__BackingField;

		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		[CompilerGenerated]
		private float _003CGpuFrameTime_003Ek__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private float _003COverallFrameTime_003Ek__BackingField;

		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		[CompilerGenerated]
		private ClusterInfo _003CClusterInfo_003Ek__BackingField;

		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		[CompilerGenerated]
		private PerformanceMode _003CPerformanceMode_003Ek__BackingField;

		public Feature ChangeFlags
		{
			[IsReadOnly]
			get;
			set; }

		public float TemperatureLevel
		{
			[IsReadOnly]
			get;
			set; }

		public float TemperatureTrend
		{
			[IsReadOnly]
			get;
			set; }

		public WarningLevel WarningLevel
		{
			[CompilerGenerated]
			[IsReadOnly]
			get
			{
				return _003CWarningLevel_003Ek__BackingField;
			}
		}

		public int CpuPerformanceLevel
		{
			[IsReadOnly]
			get;
			set; }

		public int GpuPerformanceLevel
		{
			[IsReadOnly]
			get;
			set; }

		public bool PerformanceLevelControlAvailable
		{
			[IsReadOnly]
			get;
			set; }

		public float CpuFrameTime
		{
			[IsReadOnly]
			[CompilerGenerated]
			get
			{
				return _003CCpuFrameTime_003Ek__BackingField;
			}
		}

		public float GpuFrameTime
		{
			[IsReadOnly]
			[CompilerGenerated]
			get
			{
				return _003CGpuFrameTime_003Ek__BackingField;
			}
		}

		public float OverallFrameTime
		{
			[CompilerGenerated]
			[IsReadOnly]
			get
			{
				return _003COverallFrameTime_003Ek__BackingField;
			}
		}

		public bool CpuPerformanceBoost
		{
			[IsReadOnly]
			get;
			set; }

		public bool GpuPerformanceBoost
		{
			[IsReadOnly]
			get;
			set; }

		public ClusterInfo ClusterInfo
		{
			[IsReadOnly]
			[CompilerGenerated]
			get
			{
				return _003CClusterInfo_003Ek__BackingField;
			}
		}

		public PerformanceMode PerformanceMode
		{
			[IsReadOnly]
			[CompilerGenerated]
			get
			{
				return _003CPerformanceMode_003Ek__BackingField;
			}
		}
	}
}
