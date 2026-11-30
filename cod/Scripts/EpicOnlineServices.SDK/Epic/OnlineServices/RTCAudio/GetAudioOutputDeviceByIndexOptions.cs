using System.Runtime.CompilerServices;

namespace Epic.OnlineServices.RTCAudio
{
	public struct GetAudioOutputDeviceByIndexOptions
	{
		public uint DeviceInfoIndex
		{
			[IsReadOnly]
			get;
			set; }
	}
}
