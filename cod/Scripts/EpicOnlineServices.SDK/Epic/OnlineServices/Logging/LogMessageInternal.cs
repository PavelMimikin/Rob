using System;

namespace Epic.OnlineServices.Logging
{
	internal struct LogMessageInternal : IGettable<LogMessage>
	{
		private IntPtr m_Category;

		private IntPtr m_Message;

		private LogLevel m_Level;

		public void Get(out LogMessage other)
		{
			other = default(LogMessage);
		}
	}
}
