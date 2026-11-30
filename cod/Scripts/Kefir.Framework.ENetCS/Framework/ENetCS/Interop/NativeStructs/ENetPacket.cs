using System;
using Framework.ENetCS.Managed;

namespace Framework.ENetCS.Interop.NativeStructs
{
	public struct ENetPacket
	{
		public UIntPtr referenceCount;

		public PacketFlags flags;

		public unsafe void* data;

		public UIntPtr dataLength;

		public IntPtr freeCallback;

		public unsafe void* userData;
	}
}
