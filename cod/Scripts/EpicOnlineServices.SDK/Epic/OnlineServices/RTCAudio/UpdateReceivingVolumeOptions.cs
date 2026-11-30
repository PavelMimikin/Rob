using System.Runtime.CompilerServices;

namespace Epic.OnlineServices.RTCAudio
{
	public struct UpdateReceivingVolumeOptions
	{
		public ProductUserId LocalUserId
		{
			[IsReadOnly]
			get;
			set; }

		public Utf8String RoomName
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
