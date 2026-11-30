using DevToDev.Core.External.Modules.Logging;
using DevToDev.Core.Internal.Logs;

namespace AnalyticsWindows.Analytics.Platform.Windows.Logger
{
	internal class UnityLogStreamer : ILogStreamer
	{
		public string Formatting(ELogLevel logLevel, string message)
		{
			return null;
		}

		public void WriteLine(ELogLevel logLevel, string message)
		{
		}
	}
}
