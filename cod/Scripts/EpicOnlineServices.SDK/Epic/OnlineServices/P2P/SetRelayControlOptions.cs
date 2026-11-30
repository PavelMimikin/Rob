using System.Runtime.CompilerServices;

namespace Epic.OnlineServices.P2P
{
	public struct SetRelayControlOptions
	{
		public RelayControl RelayControl
		{
			[IsReadOnly]
			get;
			set; }
	}
}
