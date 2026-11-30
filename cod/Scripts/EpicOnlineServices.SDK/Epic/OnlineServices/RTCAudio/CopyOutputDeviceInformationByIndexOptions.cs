using System.Runtime.CompilerServices;

namespace Epic.OnlineServices.RTCAudio
{
	public struct CopyOutputDeviceInformationByIndexOptions
	{
		public uint DeviceIndex
		{
			[IsReadOnly]
			get;
			set; }
	}
}
