using System;
using Framework.ENetCS.Managed;

namespace Framework.ENetCS.Interop.NativeStructs
{
	public struct ENetPeer
	{
		public ENetListNode dispatchList;

		public unsafe ENetHost* host;

		public ushort outgoingPeerId;

		public ushort incomingPeerId;

		public uint connectId;

		public byte outgoingSessionId;

		public byte incomingSessionId;

		public ENetAddress address;

		public IntPtr data;

		public PeerState state;

		public unsafe ENetChannel* channels;

		public byte channelCount;

		public uint incomingBandwidth;

		public uint outgoingBandwidth;

		public uint incomingBandwidthThrottleEpoch;

		public uint outgoingBandwidthThrottleEpoch;

		public uint incomingDataTotal;

		public uint outgoingDataTotal;

		public uint lastSendTime;

		public uint lastReceiveTime;

		public uint nextTimeout;

		public uint earliestTimeout;

		public uint packetLossEpoch;

		public uint packetsSent;

		public uint packetsLost;

		public uint packetLoss;

		public uint packetLossVariance;

		public uint packetThrottle;

		public uint packetThrottleLimit;

		public uint packetThrottleCounter;

		public uint packetThrottleEpoch;

		public uint packetThrottleAcceleration;

		public uint packetThrottleDeceleration;

		public uint packetThrottleInterval;

		public uint pingInterval;

		public uint timeoutLimit;

		public uint timeoutMinimum;

		public uint timeoutMaximum;

		public uint lastRoundTripTime;

		public uint lowestRoundTripTime;

		public uint lastRoundTripTimeVariance;

		public uint highestRoundTripTimeVariance;

		public uint roundTripTime;

		public uint roundTripTimeVariance;

		public uint mtu;

		public uint windowSize;

		public uint reliableDataInTransit;

		public ushort outgoingReliableSequenceNumber;

		public ENetList acknowledgements;

		public ENetList sentReliableCommands;

		public ENetList outgoingSendReliableCommands;

		public ENetList outgoingCommands;

		public ENetList dispatchedCommands;

		public ushort flags;

		public ushort reserved;

		public ushort incomingUnsequencedGroup;

		public ushort outgoingUnsequencedGroup;

		public unsafe fixed uint unsequencedWindow[32];

		public uint eventData;

		public UIntPtr totalWaitingData;

		public uint lastSentIncomingBandwidth;

		public uint lastSentOutgoingBandwidth;
	}
}
