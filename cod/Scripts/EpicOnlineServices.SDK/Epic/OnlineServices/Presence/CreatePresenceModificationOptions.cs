using System.Runtime.CompilerServices;

namespace Epic.OnlineServices.Presence
{
	public struct CreatePresenceModificationOptions
	{
		public EpicAccountId LocalUserId
		{
			[IsReadOnly]
			get;
			set; }
	}
}
