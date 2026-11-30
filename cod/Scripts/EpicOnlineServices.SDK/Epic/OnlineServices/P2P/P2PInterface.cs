using System;

namespace Epic.OnlineServices.P2P
{
	public sealed class P2PInterface : Handle
	{
		public const int ACCEPTCONNECTION_API_LATEST = 1;

		public const int ADDNOTIFYINCOMINGPACKETQUEUEFULL_API_LATEST = 1;

		public const int ADDNOTIFYPEERCONNECTIONCLOSED_API_LATEST = 1;

		public const int ADDNOTIFYPEERCONNECTIONESTABLISHED_API_LATEST = 1;

		public const int ADDNOTIFYPEERCONNECTIONINTERRUPTED_API_LATEST = 1;

		public const int ADDNOTIFYPEERCONNECTIONREQUEST_API_LATEST = 1;

		public const int CLEARPACKETQUEUE_API_LATEST = 1;

		public const int CLOSECONNECTIONS_API_LATEST = 1;

		public const int CLOSECONNECTION_API_LATEST = 1;

		public const int GETNATTYPE_API_LATEST = 1;

		public const int GETNEXTRECEIVEDPACKETSIZE_API_LATEST = 2;

		public const int GETPACKETQUEUEINFO_API_LATEST = 1;

		public const int GETPORTRANGE_API_LATEST = 1;

		public const int GETRELAYCONTROL_API_LATEST = 1;

		public const int MAX_CONNECTIONS = 32;

		public const int MAX_PACKET_SIZE = 1170;

		public const int MAX_QUEUE_SIZE_UNLIMITED = 0;

		public const int QUERYNATTYPE_API_LATEST = 1;

		public const int RECEIVEPACKET_API_LATEST = 2;

		public const int SENDPACKET_API_LATEST = 3;

		public const int SETPACKETQUEUESIZE_API_LATEST = 1;

		public const int SETPORTRANGE_API_LATEST = 1;

		public const int SETRELAYCONTROL_API_LATEST = 1;

		public const int SOCKETID_API_LATEST = 1;

		public const int SOCKETID_SOCKETNAME_SIZE = 33;

		public Result ReceivePacket(ref ReceivePacketOptions options, ref ProductUserId outPeerId, ref SocketId outSocketId, out byte outChannel, ArraySegment<byte> outData, out uint outBytesWritten)
		{
			outChannel = default(byte);
			outBytesWritten = default(uint);
			return Result.Success;
		}

		public P2PInterface()
		{
		}

		public P2PInterface(IntPtr innerHandle)
		{
		}

		public Result AcceptConnection(ref AcceptConnectionOptions options)
		{
			return Result.Success;
		}

		public ulong AddNotifyIncomingPacketQueueFull(ref AddNotifyIncomingPacketQueueFullOptions options, object clientData, OnIncomingPacketQueueFullCallback incomingPacketQueueFullHandler)
		{
			return 0uL;
		}

		public ulong AddNotifyPeerConnectionClosed(ref AddNotifyPeerConnectionClosedOptions options, object clientData, OnRemoteConnectionClosedCallback connectionClosedHandler)
		{
			return 0uL;
		}

		public ulong AddNotifyPeerConnectionEstablished(ref AddNotifyPeerConnectionEstablishedOptions options, object clientData, OnPeerConnectionEstablishedCallback connectionEstablishedHandler)
		{
			return 0uL;
		}

		public ulong AddNotifyPeerConnectionInterrupted(ref AddNotifyPeerConnectionInterruptedOptions options, object clientData, OnPeerConnectionInterruptedCallback connectionInterruptedHandler)
		{
			return 0uL;
		}

		public ulong AddNotifyPeerConnectionRequest(ref AddNotifyPeerConnectionRequestOptions options, object clientData, OnIncomingConnectionRequestCallback connectionRequestHandler)
		{
			return 0uL;
		}

		public Result ClearPacketQueue(ref ClearPacketQueueOptions options)
		{
			return Result.Success;
		}

		public Result CloseConnection(ref CloseConnectionOptions options)
		{
			return Result.Success;
		}

		public Result CloseConnections(ref CloseConnectionsOptions options)
		{
			return Result.Success;
		}

		public Result GetNATType(ref GetNATTypeOptions options, out NATType outNATType)
		{
			outNATType = default(NATType);
			return Result.Success;
		}

		public Result GetNextReceivedPacketSize(ref GetNextReceivedPacketSizeOptions options, out uint outPacketSizeBytes)
		{
			outPacketSizeBytes = default(uint);
			return Result.Success;
		}

		public Result GetPacketQueueInfo(ref GetPacketQueueInfoOptions options, out PacketQueueInfo outPacketQueueInfo)
		{
			outPacketQueueInfo = default(PacketQueueInfo);
			return Result.Success;
		}

		public Result GetPortRange(ref GetPortRangeOptions options, out ushort outPort, out ushort outNumAdditionalPortsToTry)
		{
			outPort = default(ushort);
			outNumAdditionalPortsToTry = default(ushort);
			return Result.Success;
		}

		public Result GetRelayControl(ref GetRelayControlOptions options, out RelayControl outRelayControl)
		{
			outRelayControl = default(RelayControl);
			return Result.Success;
		}

		public void QueryNATType(ref QueryNATTypeOptions options, object clientData, OnQueryNATTypeCompleteCallback completionDelegate)
		{
		}

		public void RemoveNotifyIncomingPacketQueueFull(ulong notificationId)
		{
		}

		public void RemoveNotifyPeerConnectionClosed(ulong notificationId)
		{
		}

		public void RemoveNotifyPeerConnectionEstablished(ulong notificationId)
		{
		}

		public void RemoveNotifyPeerConnectionInterrupted(ulong notificationId)
		{
		}

		public void RemoveNotifyPeerConnectionRequest(ulong notificationId)
		{
		}

		public Result SendPacket(ref SendPacketOptions options)
		{
			return Result.Success;
		}

		public Result SetPacketQueueSize(ref SetPacketQueueSizeOptions options)
		{
			return Result.Success;
		}

		public Result SetPortRange(ref SetPortRangeOptions options)
		{
			return Result.Success;
		}

		public Result SetRelayControl(ref SetRelayControlOptions options)
		{
			return Result.Success;
		}
	}
}
