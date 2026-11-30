using System;
using Framework.ENetCS.Interop.NativeStructs;

namespace Framework.ENetCS.Managed
{
	public struct Packet : IDisposable
	{
		private unsafe ENetPacket* _packet;

		public unsafe ENetPacket* NativeData
		{
			get
			{
				return null;
			}
		}

		public unsafe Packet(ENetPacket* packet)
		{
			_packet = null;
		}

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
}
