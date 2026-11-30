using System.Runtime.CompilerServices;

namespace Epic.OnlineServices.Presence
{
	public struct PresenceModificationSetStatusOptions
	{
		public Status Status
		{
			[IsReadOnly]
			get;
			set; }
	}
}
