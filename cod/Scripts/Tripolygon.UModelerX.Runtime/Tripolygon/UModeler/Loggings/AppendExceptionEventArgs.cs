using System;
using System.Runtime.CompilerServices;

namespace Tripolygon.UModeler.Loggings
{
	public sealed class AppendExceptionEventArgs : EventArgs
	{
		[CompilerGenerated]
		private readonly ILogAppender _003CAppender_003Ek__BackingField;

		[CompilerGenerated]
		private readonly UMLogInfo _003CLogInfo_003Ek__BackingField;

		[CompilerGenerated]
		private readonly Exception _003CException_003Ek__BackingField;

		public ILogAppender Appender
		{
			[CompilerGenerated]
			get
			{
				return _003CAppender_003Ek__BackingField;
			}
		}

		public UMLogInfo LogInfo
		{
			[CompilerGenerated]
			get
			{
				return _003CLogInfo_003Ek__BackingField;
			}
		}

		public Exception Exception
		{
			[CompilerGenerated]
			get
			{
				return _003CException_003Ek__BackingField;
			}
		}

		public AppendExceptionEventArgs(ILogAppender appender, UMLogInfo logInfo, Exception exception)
		{
		}
	}
}
