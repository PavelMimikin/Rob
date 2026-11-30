using System;
using Epic.OnlineServices.AntiCheatCommon;

namespace Epic.OnlineServices.AntiCheatServer
{
	internal struct RegisterClientOptionsInternal : ISettable<RegisterClientOptions>, IDisposable
	{
		private int m_ApiVersion;

		private IntPtr m_ClientHandle;

		private AntiCheatCommonClientType m_ClientType;

		private AntiCheatCommonClientPlatform m_ClientPlatform;

		private IntPtr m_AccountId_DEPRECATED;

		private IntPtr m_IpAddress;

		private IntPtr m_UserId;

		private int m_Reserved01;

		private int m_Reserved02;

		public void Set(ref RegisterClientOptions other)
		{
		}

		public void Dispose()
		{
		}
	}
}
