using System;
using Framework.ENetCS.Interop.NativeStructs;

namespace Framework.ENetCS.Managed;

public unsafe struct Packet(ENetPacket* packet) : IDisposable
{
	private unsafe ENetPacket* _packet = null;

	public unsafe ENetPacket* NativeData => null;

	public unsafe void Create(void* data, int length, PacketFlags flags)
	{
	}

	public void Dispose()
	{
	}

	private void CheckCreated()
	{
	}
}
