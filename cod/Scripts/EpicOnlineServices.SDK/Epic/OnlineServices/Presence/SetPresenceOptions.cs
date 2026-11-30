using System.Runtime.CompilerServices;

namespace Epic.OnlineServices.Presence
{
	public struct SetPresenceOptions
	{
		public EpicAccountId LocalUserId
		{
			[IsReadOnly]
			get;
			set; }

		public PresenceModification PresenceModificationHandle
		{
			[IsReadOnly]
			get;
			set; }
	}
}
