using System.Runtime.CompilerServices;

namespace Epic.OnlineServices.Lobby
{
	public struct LobbySearchSetParameterOptions
	{
		public AttributeData? Parameter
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
