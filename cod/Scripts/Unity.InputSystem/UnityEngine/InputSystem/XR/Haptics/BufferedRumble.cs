using System.Runtime.CompilerServices;

namespace UnityEngine.InputSystem.XR.Haptics
{
	public struct BufferedRumble
	{
		public HapticCapabilities capabilities
		{
			[IsReadOnly]
			get;
			private set; }

		private InputDevice device
		{
			[IsReadOnly]
			get;
			set; }

		public BufferedRumble(InputDevice device)
		{
			capabilities = default(HapticCapabilities);
			this.device = null;
		}

		public void EnqueueRumble(byte[] samples)
		{
		}
	}
}
