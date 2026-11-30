using System;

namespace Epic.OnlineServices.Sanctions
{
	internal struct PlayerSanctionInternal : IGettable<PlayerSanction>
	{
		private int m_ApiVersion;

		private long m_TimePlaced;

		private IntPtr m_Action;

		private long m_TimeExpires;

		private IntPtr m_ReferenceId;

		public void Get(out PlayerSanction other)
		{
			other = default(PlayerSanction);
		}
	}
}
