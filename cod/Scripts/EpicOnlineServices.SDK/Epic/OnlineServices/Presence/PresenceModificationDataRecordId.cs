using System.Runtime.CompilerServices;

namespace Epic.OnlineServices.Presence
{
	public struct PresenceModificationDataRecordId
	{
		public Utf8String Key
		{
			[IsReadOnly]
			get;
			set; }
	}
}
