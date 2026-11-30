using System;

namespace Framework.ENetCS.Interop.NativeStructs
{
	public struct ENetAddress
	{
		[NonSerialized]
		public ushort family;

		[NonSerialized]
		public ushort port;

		[NonSerialized]
		public IpAddress host;
	}
}
