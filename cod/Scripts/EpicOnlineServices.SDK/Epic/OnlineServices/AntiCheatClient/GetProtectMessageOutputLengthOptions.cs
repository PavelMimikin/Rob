using System.Runtime.CompilerServices;

namespace Epic.OnlineServices.AntiCheatClient
{
	public struct GetProtectMessageOutputLengthOptions
	{
		public uint DataLengthBytes
		{
			[IsReadOnly]
			get;
			set; }
	}
}
