using System;

namespace Epic.OnlineServices.Presence
{
	internal struct PresenceModificationSetRawRichTextOptionsInternal : ISettable<PresenceModificationSetRawRichTextOptions>, IDisposable
	{
		private int m_ApiVersion;

		private IntPtr m_RichText;

		public void Set(ref PresenceModificationSetRawRichTextOptions other)
		{
		}

		public void Dispose()
		{
		}
	}
}
