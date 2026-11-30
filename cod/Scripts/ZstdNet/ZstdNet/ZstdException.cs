using System;
using System.Runtime.CompilerServices;

namespace ZstdNet
{
	public class ZstdException : Exception
	{
		[CompilerGenerated]
		private readonly ZSTD_ErrorCode _003CCode_003Ek__BackingField;

		public ZSTD_ErrorCode Code
		{
			[CompilerGenerated]
			get
			{
				return _003CCode_003Ek__BackingField;
			}
		}

		public ZstdException(ZSTD_ErrorCode code, string message)
		{
		}
	}
}
