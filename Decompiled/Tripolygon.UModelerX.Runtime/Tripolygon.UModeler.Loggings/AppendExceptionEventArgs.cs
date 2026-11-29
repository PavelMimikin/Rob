using System;

namespace Tripolygon.UModeler.Loggings;

public sealed class AppendExceptionEventArgs : EventArgs
{
	public ILogAppender Appender { get; }

	public UMLogInfo LogInfo { get; }

	public Exception Exception { get; }

	public AppendExceptionEventArgs(ILogAppender appender, UMLogInfo logInfo, Exception exception)
	{
	}
}
