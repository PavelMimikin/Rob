using System.Runtime.CompilerServices;

namespace UnityEngine.InputSystem.XR.Haptics
{
	public struct HapticState
	{
		public uint samplesQueued
		{
			[IsReadOnly]
			get;
			private set; }

		public uint samplesAvailable
		{
			[IsReadOnly]
			get;
			private set; }

		public HapticState(uint samplesQueued, uint samplesAvailable)
		{
			this.samplesQueued = 0u;
			this.samplesAvailable = 0u;
		}
	}
}
