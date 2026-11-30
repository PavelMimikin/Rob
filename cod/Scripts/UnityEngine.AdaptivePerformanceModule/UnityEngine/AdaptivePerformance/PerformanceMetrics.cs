using System.Runtime.CompilerServices;

namespace UnityEngine.AdaptivePerformance
{
	public struct PerformanceMetrics
	{
		public int CurrentCpuLevel
		{
			[IsReadOnly]
			get;
			set; }

		public int CurrentGpuLevel
		{
			[IsReadOnly]
			get;
			set; }

		public PerformanceBottleneck PerformanceBottleneck
		{
			[IsReadOnly]
			get;
			set; }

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
			get;
			set; }
	}
}
