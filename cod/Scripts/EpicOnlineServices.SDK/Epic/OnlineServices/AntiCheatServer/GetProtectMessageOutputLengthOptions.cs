using System.Runtime.CompilerServices;

namespace Epic.OnlineServices.AntiCheatServer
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
