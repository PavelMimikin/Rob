using System;
using System.Runtime.CompilerServices;

namespace Epic.OnlineServices.AntiCheatServer
{
	public struct UnprotectMessageOptions
	{
		public IntPtr ClientHandle
		{
			[IsReadOnly]
			get;
			set; }

		public ArraySegment<byte> Data
		{
			[IsReadOnly]
			get;
			set; }

		public uint OutBufferSizeBytes
		{
			[IsReadOnly]
			get;
			set; }
	}
}
