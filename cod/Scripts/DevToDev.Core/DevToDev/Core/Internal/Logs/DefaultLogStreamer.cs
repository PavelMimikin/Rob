using DevToDev.Core.External.Modules.Logging;

namespace DevToDev.Core.Internal.Logs
{
	internal sealed class DefaultLogStreamer : ILogStreamer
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
