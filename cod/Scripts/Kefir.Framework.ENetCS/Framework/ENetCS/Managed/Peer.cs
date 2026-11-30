using System;
using System.Net;
using System.Runtime.CompilerServices;
using Framework.ENetCS.Interop.NativeStructs;

namespace Framework.ENetCS.Managed
{
	[IsReadOnly]
	public struct Peer : IEquatable<Peer>
	{
		private unsafe readonly ENetPeer* _peer;

		public uint ConnectId
		{
			get
			{
				return 0u;
			}
		}

		public uint Mtu
		{
			get
			{
				return 0u;
			}
		}

		public uint RoundTripTime
		{
			get
			{
				return 0u;
			}
			set
			{
			}
		}

		public uint LastRoundTripTime
		{
			get
			{
				return 0u;
			}
			set
			{
			}
		}

		public uint LowestRoundTripTime
		{
			get
			{
				return 0u;
			}
			set
			{
			}
		}

		public uint PacketsLost
		{
			get
			{
				return 0u;
			}
		}

		public uint PacketLoss
		{
			get
			{
				return 0u;
			}
		}

		public uint PacketsSent
		{
			get
			{
				return 0u;
			}
		}

		public uint IncomingDataTotal
		{
			get
			{
				return 0u;
			}
		}

		public uint OutgoingDataTotal
		{
			get
			{
				return 0u;
			}
		}

		public unsafe ENetPeer* NativeData
		{
			get
			{
				return null;
			}
		}

		public PeerState State
		{
			get
			{
				return PeerState.Disconnected;
			}
		}

		public IntPtr UserData
		{
			get
			{
				return (IntPtr)0;
			}
			set
			{
			}
		}

		public unsafe Peer(ENetPeer* peer)
		{
			_peer = null;
		}

		[NullableContext(1)]
		public IPEndPoint GetRemoteEndPoint()
		{
			return null;
		}

		private void CheckCreated()
		{
		}

		public void ConfigureThrottle(uint interval, uint acceleration, uint deceleration)
		{
		}

		public void SetTimeout(uint timeoutLimit, uint timeoutMinimum, uint timeoutMaximum)
		{
		}

		public void SetPingInterval(uint pingInterval)
		{
		}

		public void Disconnect(uint data)
		{
		}

		public void DisconnectLater(uint data)
		{
		}

		public void DisconnectNow(uint data)
		{
		}

		public bool Send(byte channelId, ReadOnlySpan<byte> data, PacketFlags flags)
		{
			return false;
		}

		public bool Equals(Peer other)
		{
			return false;
		}

		[NullableContext(2)]
		public override bool Equals(object obj)
		{
			return false;
		}

		public override int GetHashCode()
		{
			return 0;
		}
	}
}
