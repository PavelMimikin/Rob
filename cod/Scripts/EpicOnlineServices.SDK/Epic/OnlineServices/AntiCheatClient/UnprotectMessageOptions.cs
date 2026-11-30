using System;
using System.Runtime.CompilerServices;

namespace Epic.OnlineServices.AntiCheatClient
{
	public struct UnprotectMessageOptions
	{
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
