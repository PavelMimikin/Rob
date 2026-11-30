using System.Runtime.CompilerServices;

namespace Epic.OnlineServices.Presence
{
	public struct PresenceModificationSetDataOptions
	{
		public DataRecord[] Records
		{
			[IsReadOnly]
			get;
			set; }
	}
}
