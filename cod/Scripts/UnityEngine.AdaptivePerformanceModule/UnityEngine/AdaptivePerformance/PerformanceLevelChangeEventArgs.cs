using System.Runtime.CompilerServices;

namespace UnityEngine.AdaptivePerformance
{
	public struct PerformanceLevelChangeEventArgs
	{
		public int CpuLevel
		{
			[IsReadOnly]
			get;
			set; }

		public int CpuLevelDelta
		{
			[IsReadOnly]
			get;
			set; }

		public int GpuLevel
		{
			[IsReadOnly]
			get;
			set; }

		public int GpuLevelDelta
		{
			[IsReadOnly]
			get;
			set; }

		public PerformanceControlMode PerformanceControlMode
		{
			[IsReadOnly]
			get;
			set; }

		public bool ManualOverride
		{
			[IsReadOnly]
			get;
			set; }
	}
}
