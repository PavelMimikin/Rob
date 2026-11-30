using System;

namespace Framework.ENetCS.Managed
{
	[Flags]
	public enum PacketFlags : uint
	{
		None = 0u,
		Reliable = 1u,
		Unsequenced = 2u,
		UnreliableFragmented = 8u
	}
}
