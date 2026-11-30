using System;

namespace Epic.OnlineServices.UI
{
	internal struct ReportInputStateOptionsInternal : ISettable<ReportInputStateOptions>, IDisposable
	{
		private int m_ApiVersion;

		private InputStateButtonFlags m_ButtonDownFlags;

		private int m_AcceptIsFaceButtonRight;

		private int m_MouseButtonDown;

		private uint m_MousePosX;

		private uint m_MousePosY;

		private uint m_GamepadIndex;

		private float m_LeftStickX;

		private float m_LeftStickY;

		private float m_RightStickX;

		private float m_RightStickY;

		private float m_LeftTrigger;

		private float m_RightTrigger;

		public void Set(ref ReportInputStateOptions other)
		{
		}

		public void Dispose()
		{
		}
	}
}
