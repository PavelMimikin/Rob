using System;
using System.Net;
using System.Net.Sockets;
using System.Runtime.CompilerServices;
using Framework.ENetCS.Interop.NativeStructs;

namespace Framework.ENetCS.Managed
{
	public sealed class Host : IDisposable
	{
		private unsafe ENetHost* _host;

		public uint Mtu
		{
			get
			{
				return 0u;
			}
		}

		public uint ServiceTime
		{
			get
			{
				return 0u;
			}
		}

		public uint TotalQueued
		{
			get
			{
				return 0u;
			}
		}

		public uint TotalSentData
		{
			get
			{
				return 0u;
			}
		}

		public uint TotalSentPackets
		{
			get
			{
				return 0u;
			}
		}

		public uint TotalReceivedData
		{
			get
			{
				return 0u;
			}
		}

		public uint TotalReceivedPackets
		{
			get
			{
				return 0u;
			}
		}

		public uint ConnectedPeers
		{
			get
			{
				return 0u;
			}
		}

		public int LastSocketError
		{
			get
			{
				return 0;
			}
		}

		public void ResetTotalSentData()
		{
		}

		public void ResetTotalSentPackets()
		{
		}

		public void ResetTotalReceivedData()
		{
		}

		public void ResetTotalReceivedPackets()
		{
		}

		public void Dispose()
		{
		}

		~Host()
		{
		}

		private static void CheckChannelLimit(int channelLimit)
		{
		}

		private void CheckCreated()
		{
		}

		[NullableContext(2)]
		public void Create(IPEndPoint endpoint, AddressFamily addressFamily, int peerLimit, int channelLimit, uint incomingBandwidth, uint outgoingBandwidth)
		{
		}

		private unsafe static ENetHost* HostCreate([Nullable(2)] IPEndPoint endpoint, AddressFamily addressFamily, int peerLimit, int channelLimit, uint incomingBandwidth, uint outgoingBandwidth)
		{
			return null;
		}

		[NullableContext(1)]
		private static ENetAddress ToNative(IPEndPoint endpoint)
		{
			return default(ENetAddress);
		}

		private void Destroy()
		{
		}

		public int CheckEvents(out Event @event)
		{
			@event = default(Event);
			return 0;
		}

		[NullableContext(1)]
		public Peer Connect(IPEndPoint endpoint, int channelLimit, uint data)
		{
			return default(Peer);
		}

		public int Service(int timeout)
		{
			return 0;
		}

		public void Checksum(bool enabled)
		{
		}

		public void CompressWithRangeCoder()
		{
		}

		public void Compress(ENetCompressor compressor)
		{
		}

		public void DoNotCompress()
		{
		}
	}
}
