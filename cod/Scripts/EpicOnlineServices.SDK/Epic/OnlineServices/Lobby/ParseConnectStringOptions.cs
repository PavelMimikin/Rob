using System.Runtime.CompilerServices;

namespace Epic.OnlineServices.Lobby
{
	public struct ParseConnectStringOptions
	{
		public Utf8String ConnectString
		{
			[IsReadOnly]
			get;
			set; }
	}
}
