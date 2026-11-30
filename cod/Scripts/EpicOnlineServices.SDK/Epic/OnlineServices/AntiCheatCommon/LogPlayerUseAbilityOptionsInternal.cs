using System;

namespace Epic.OnlineServices.AntiCheatCommon
{
	internal struct LogPlayerUseAbilityOptionsInternal : ISettable<LogPlayerUseAbilityOptions>, IDisposable
	{
		private int m_ApiVersion;

		private IntPtr m_PlayerHandle;

		private uint m_AbilityId;

		private uint m_AbilityDurationMs;

		private uint m_AbilityCooldownMs;

		public void Set(ref LogPlayerUseAbilityOptions other)
		{
		}

		public void Dispose()
		{
		}
	}
}
