using System.Runtime.CompilerServices;

namespace Epic.OnlineServices.Connect
{
	public struct CreateDeviceIdOptions
	{
		public Utf8String DeviceModel
		{
			[IsReadOnly]
			get;
			set; }
	}
}
