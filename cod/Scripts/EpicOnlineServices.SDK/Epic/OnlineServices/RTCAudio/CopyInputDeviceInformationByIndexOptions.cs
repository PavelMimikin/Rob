using System.Runtime.CompilerServices;

namespace Epic.OnlineServices.RTCAudio
{
	public struct CopyInputDeviceInformationByIndexOptions
	{
		public uint DeviceIndex
		{
			[IsReadOnly]
			get;
			set; }
	}
}
