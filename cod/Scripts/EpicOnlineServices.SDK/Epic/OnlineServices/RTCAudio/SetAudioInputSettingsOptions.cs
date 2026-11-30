using System.Runtime.CompilerServices;

namespace Epic.OnlineServices.RTCAudio
{
	public struct SetAudioInputSettingsOptions
	{
		public ProductUserId LocalUserId
		{
			[IsReadOnly]
			get;
			set; }

		public Utf8String DeviceId
		{
			[IsReadOnly]
			get;
			set; }

		public float Volume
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
