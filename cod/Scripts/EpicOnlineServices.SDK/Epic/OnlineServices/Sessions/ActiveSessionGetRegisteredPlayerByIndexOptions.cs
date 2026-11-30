using System.Runtime.CompilerServices;

namespace Epic.OnlineServices.Sessions
{
	public struct ActiveSessionGetRegisteredPlayerByIndexOptions
	{
		public uint PlayerIndex
		{
			[IsReadOnly]
			get;
			set; }
	}
}
