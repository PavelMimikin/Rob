using System;

namespace Epic.OnlineServices.Mods
{
	internal struct ModIdentifierInternal : IGettable<ModIdentifier>, ISettable<ModIdentifier>, IDisposable
	{
		private int m_ApiVersion;

		private IntPtr m_NamespaceId;

		private IntPtr m_ItemId;

		private IntPtr m_ArtifactId;

		private IntPtr m_Title;

		private IntPtr m_Version;

		public void Get(out ModIdentifier other)
		{
			other = default(ModIdentifier);
		}

		public void Set(ref ModIdentifier other)
		{
		}

		public void Dispose()
		{
		}
	}
}
