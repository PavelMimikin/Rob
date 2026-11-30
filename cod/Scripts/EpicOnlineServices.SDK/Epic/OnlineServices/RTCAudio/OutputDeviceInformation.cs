using System.Runtime.CompilerServices;

namespace Epic.OnlineServices.RTCAudio
{
	public struct OutputDeviceInformation
	{
		public bool DefaultDevice
		{
			[IsReadOnly]
			get;
			set; }

		public Utf8String DeviceId
		{
			[IsReadOnly]
			get;
			set; }

		public Utf8String DeviceName
		{
			[IsReadOnly]
			get;
			set; }
	}
}
