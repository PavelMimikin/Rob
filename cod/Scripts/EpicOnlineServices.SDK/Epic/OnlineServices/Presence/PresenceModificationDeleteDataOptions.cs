using System.Runtime.CompilerServices;

namespace Epic.OnlineServices.Presence
{
	public struct PresenceModificationDeleteDataOptions
	{
		public PresenceModificationDataRecordId[] Records
		{
			[IsReadOnly]
			get;
			set; }
	}
}
