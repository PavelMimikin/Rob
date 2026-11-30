using System.Runtime.CompilerServices;

namespace UnityEngine.AdaptivePerformance
{
	public struct FrameTiming
	{
		public float CurrentFrameTime
		{
			[IsReadOnly]
			get;
			set; }

		public float AverageFrameTime
		{
			[IsReadOnly]
			get;
			set; }

		public float CurrentGpuFrameTime
		{
			[IsReadOnly]
			get;
			set; }

		public float AverageGpuFrameTime
		{
			[IsReadOnly]
			get;
			set; }

		public float CurrentCpuFrameTime
		{
			[IsReadOnly]
			get;
			set; }

		public float AverageCpuFrameTime
		{
			[IsReadOnly]
			get;
			set; }
	}
}
