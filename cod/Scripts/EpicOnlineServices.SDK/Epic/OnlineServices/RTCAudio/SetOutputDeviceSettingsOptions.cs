using System.Runtime.CompilerServices;

namespace Epic.OnlineServices.RTCAudio
{
	public struct SetOutputDeviceSettingsOptions
	{
		public ProductUserId LocalUserId
		{
			[IsReadOnly]
			get;
			set; }

		public Utf8String RealDeviceId
		{
			[IsReadOnly]
			get;
			set; }
	}
}
