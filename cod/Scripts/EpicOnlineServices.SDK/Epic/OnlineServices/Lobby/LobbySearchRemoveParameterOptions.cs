using System.Runtime.CompilerServices;

namespace Epic.OnlineServices.Lobby
{
	public struct LobbySearchRemoveParameterOptions
	{
		public Utf8String Key
		{
			[IsReadOnly]
			get;
			set; }

		public ComparisonOp ComparisonOp
		{
			[IsReadOnly]
			get;
			set; }
	}
}
