using System;
using System.Runtime.CompilerServices;

namespace Epic.OnlineServices.AntiCheatCommon
{
	public struct LogEventOptions
	{
		public IntPtr ClientHandle
		{
			[IsReadOnly]
			get;
			set; }

		public uint EventId
		{
			[IsReadOnly]
			get;
			set; }

		public LogEventParamPair[] Params
		{
			[IsReadOnly]
			get;
			set; }
	}
}
