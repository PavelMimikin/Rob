using System;

namespace Epic.OnlineServices.Presence
{
	internal struct InfoInternal : IGettable<Info>
	{
		private int m_ApiVersion;

		private Status m_Status;

		private IntPtr m_UserId;

		private IntPtr m_ProductId;

		private IntPtr m_ProductVersion;

		private IntPtr m_Platform;

		private IntPtr m_RichText;

		private int m_RecordsCount;

		private IntPtr m_Records;

		private IntPtr m_ProductName;

		private IntPtr m_IntegratedPlatform;

		public void Get(out Info other)
		{
			other = default(Info);
		}
	}
}
