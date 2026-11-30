using System.Runtime.CompilerServices;

namespace Epic.OnlineServices.P2P
{
	public struct SetPortRangeOptions
	{
		public ushort Port
		{
			[IsReadOnly]
			get;
			set; }

		public ushort MaxAdditionalPortsToTry
		{
			[IsReadOnly]
			get;
			set; }
	}
}
