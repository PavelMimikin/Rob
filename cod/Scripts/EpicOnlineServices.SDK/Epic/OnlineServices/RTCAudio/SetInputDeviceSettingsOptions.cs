using System.Runtime.CompilerServices;

namespace Epic.OnlineServices.RTCAudio
{
	public struct SetInputDeviceSettingsOptions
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

		public bool PlatformAEC
		{
			[IsReadOnly]
			get;
			set; }
	}
}
