using System;

namespace Epic.OnlineServices.UI
{
	internal struct RectInternal : ISettable<Rect>, IDisposable
	{
		private int m_ApiVersion;

		private int m_X;

		private int m_Y;

		private uint m_Width;

		private uint m_Height;

		public void Set(ref Rect other)
		{
		}

		public void Dispose()
		{
		}
	}
}
