using System.Runtime.CompilerServices;

namespace Epic.OnlineServices.RTCAudio
{
	public struct GetAudioInputDeviceByIndexOptions
	{
		public uint DeviceInfoIndex
		{
			[IsReadOnly]
			get;
			set; }
	}
}
