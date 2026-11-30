using System;

namespace Epic.OnlineServices.AntiCheatCommon
{
	internal struct LogPlayerTickOptionsInternal : ISettable<LogPlayerTickOptions>, IDisposable
	{
		private int m_ApiVersion;

		private IntPtr m_PlayerHandle;

		private IntPtr m_PlayerPosition;

		private IntPtr m_PlayerViewRotation;

		private int m_IsPlayerViewZoomed;

		private float m_PlayerHealth;

		private AntiCheatCommonPlayerMovementState m_PlayerMovementState;

		private IntPtr m_PlayerViewPosition;

		public void Set(ref LogPlayerTickOptions other)
		{
		}

		public void Dispose()
		{
		}
	}
}
