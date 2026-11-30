using System.Runtime.CompilerServices;

namespace UnityEngine.AdaptivePerformance
{
	public struct PerformanceBoostChangeEventArgs
	{
		public bool CpuBoost
		{
			[IsReadOnly]
			get;
			set; }

		public bool GpuBoost
		{
			[IsReadOnly]
			get;
			set; }
	}
}
