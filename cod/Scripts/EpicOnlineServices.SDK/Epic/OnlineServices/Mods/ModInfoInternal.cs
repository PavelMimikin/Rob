using System;

namespace Epic.OnlineServices.Mods
{
	internal struct ModInfoInternal : IGettable<ModInfo>
	{
		private int m_ApiVersion;

		private int m_ModsCount;

		private IntPtr m_Mods;

		private ModEnumerationType m_Type;

		public void Get(out ModInfo other)
		{
			other = default(ModInfo);
		}
	}
}
