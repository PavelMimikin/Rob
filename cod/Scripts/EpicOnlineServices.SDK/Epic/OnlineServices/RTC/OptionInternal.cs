using System;

namespace Epic.OnlineServices.RTC
{
	internal struct OptionInternal : IGettable<Option>
	{
		private int m_ApiVersion;

		private IntPtr m_Key;

		private IntPtr m_Value;

		public void Get(out Option other)
		{
			other = default(Option);
		}
	}
}
