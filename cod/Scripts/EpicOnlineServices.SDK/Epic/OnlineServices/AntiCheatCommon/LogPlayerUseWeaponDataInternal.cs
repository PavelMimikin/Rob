using System;

namespace Epic.OnlineServices.AntiCheatCommon
{
	internal struct LogPlayerUseWeaponDataInternal : ISettable<LogPlayerUseWeaponData>, IDisposable
	{
		private IntPtr m_PlayerHandle;

		private IntPtr m_PlayerPosition;

		private IntPtr m_PlayerViewRotation;

		private int m_IsPlayerViewZoomed;

		private int m_IsMeleeAttack;

		private IntPtr m_WeaponName;

		public void Set(ref LogPlayerUseWeaponData other)
		{
		}

		public void Dispose()
		{
		}
	}
}
