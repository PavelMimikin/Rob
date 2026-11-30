using System;

namespace Epic.OnlineServices.P2P
{
	internal struct SetPacketQueueSizeOptionsInternal : ISettable<SetPacketQueueSizeOptions>, IDisposable
	{
		private int m_ApiVersion;

		private ulong m_IncomingPacketQueueMaxSizeBytes;

		private ulong m_OutgoingPacketQueueMaxSizeBytes;

		public void Set(ref SetPacketQueueSizeOptions other)
		{
		}

		public void Dispose()
		{
		}
	}
}
