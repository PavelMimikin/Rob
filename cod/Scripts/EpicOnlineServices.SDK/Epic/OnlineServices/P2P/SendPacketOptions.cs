using System;
using System.Runtime.CompilerServices;

namespace Epic.OnlineServices.P2P
{
	public struct SendPacketOptions
	{
		public ProductUserId LocalUserId
		{
			[IsReadOnly]
			get;
			set; }

		public ProductUserId RemoteUserId
		{
			[IsReadOnly]
			get;
			set; }

		public SocketId? SocketId
		{
			[IsReadOnly]
			get;
			set; }

		public byte Channel
		{
			[IsReadOnly]
			get;
			set; }

		public ArraySegment<byte> Data
		{
			[IsReadOnly]
			get;
			set; }

		public bool AllowDelayedDelivery
		{
			[IsReadOnly]
			get;
			set; }

		public PacketReliability Reliability
		{
			[IsReadOnly]
			get;
			set; }

		public bool DisableAutoAcceptConnection
		{
			[IsReadOnly]
			get;
			set; }
	}
}
