using System;
using System.Runtime.CompilerServices;

namespace Epic.OnlineServices.AntiCheatClient
{
	public struct Reserved02Options
	{
		public long Reserved1
		{
			[IsReadOnly]
			get;
			set; }

		public uint Reserved2
		{
			[IsReadOnly]
			get;
			set; }

		public uint Reserved3
		{
			[IsReadOnly]
			get;
			set; }

		public IntPtr Reserved4
		{
			[IsReadOnly]
			get;
			set; }
	}
}
