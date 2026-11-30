using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Epic.OnlineServices.P2P
{
	[StructLayout(LayoutKind.Sequential, Pack = 8)]
	public struct ReceivePacketOptions
	{
		internal byte[] m_RequestedChannel;

		public ProductUserId LocalUserId
		{
			[IsReadOnly]
			get;
			set; }

		public uint MaxDataSizeBytes
		{
			[IsReadOnly]
			get;
			set; }

		public byte? RequestedChannel
		{
			get
			{
				return null;
			}
			set
			{
			}
		}
	}
}
