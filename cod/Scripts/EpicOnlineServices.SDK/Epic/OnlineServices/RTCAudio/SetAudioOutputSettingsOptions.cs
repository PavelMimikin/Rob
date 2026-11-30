using System.Runtime.CompilerServices;

namespace Epic.OnlineServices.RTCAudio
{
	public struct SetAudioOutputSettingsOptions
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
	}
}
