using System.Runtime.InteropServices;

namespace Framework.ENetCS.Interop.NativeStructs
{
	[StructLayout(LayoutKind.Explicit)]
	public struct IpAddress
	{
		[FieldOffset(0)]
		public Ipv4Address ipv4Address;

		[FieldOffset(0)]
		public Ipv6Address ipv6Address;
	}
}
