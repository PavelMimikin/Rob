using System;
using System.Buffers;
using Framework.ENetCS.Managed;

namespace Framework.Network.MemoryOwner
{
	public class PacketMemoryOwner : MemoryManager<byte>
	{
		private Packet _packet;

		private int _disposed;

		public PacketMemoryOwner(Packet packet)
		{
		}

		public override Span<byte> GetSpan()
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0008: Unknown result type (might be due to invalid IL or missing references)
			return default(Span<byte>);
		}

		public override MemoryHandle Pin(int elementIndex = 0)
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0008: Unknown result type (might be due to invalid IL or missing references)
			return default(MemoryHandle);
		}

		public override void Unpin()
		{
		}

		protected override void Dispose(bool disposing)
		{
		}

		private void ThrowIfDisposed()
		{
		}
	}
}
