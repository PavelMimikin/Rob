namespace Framework.ENetCS.Interop.NativeStructs
{
	public struct ENetChannel
	{
		public ushort outgoingReliableSequenceNumber;

		public ushort outgoingUnreliableSequenceNumber;

		public ushort usedReliableWindows;

		public unsafe fixed ushort reliableWindows[16];

		public ushort incomingReliableSequenceNumber;

		public ushort incomingUnreliableSequenceNumber;

		public ENetList incomingReliableCommands;

		public ENetList incomingUnreliableCommands;
	}
}
