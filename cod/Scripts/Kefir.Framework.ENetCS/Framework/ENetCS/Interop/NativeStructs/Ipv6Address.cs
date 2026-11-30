namespace Framework.ENetCS.Interop.NativeStructs
{
	public struct Ipv6Address
	{
		public uint flowInfo;

		public unsafe fixed uint host[4];

		public uint scopeId;
	}
}
