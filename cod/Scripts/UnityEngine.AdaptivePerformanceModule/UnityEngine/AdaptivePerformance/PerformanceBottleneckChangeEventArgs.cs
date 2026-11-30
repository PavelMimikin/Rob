using System.Runtime.CompilerServices;

namespace UnityEngine.AdaptivePerformance
{
	public struct PerformanceBottleneckChangeEventArgs
	{
		public PerformanceBottleneck PerformanceBottleneck
		{
			[IsReadOnly]
			get;
			set; }
	}
}
