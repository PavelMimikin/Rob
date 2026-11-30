using System;

namespace Epic.OnlineServices.Sessions
{
	public sealed class ActiveSession : Handle
	{
		public ActiveSession()
		{
		}

		public ActiveSession(IntPtr innerHandle)
		{
		}

		public Result CopyInfo(ref ActiveSessionCopyInfoOptions options, out ActiveSessionInfo? outActiveSessionInfo)
		{
			outActiveSessionInfo = null;
			return Result.Success;
		}

		public ProductUserId GetRegisteredPlayerByIndex(ref ActiveSessionGetRegisteredPlayerByIndexOptions options)
		{
			return null;
		}

		public uint GetRegisteredPlayerCount(ref ActiveSessionGetRegisteredPlayerCountOptions options)
		{
			return 0u;
		}

		public void Release()
		{
		}
	}
}
