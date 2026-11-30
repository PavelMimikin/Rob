using DevToDev.Core.External.Modules.Logging;

namespace DevToDev.Core.Internal.Logs
{
	internal interface ILogStreamer
	{
		string Formatting(ELogLevel logLevel, string message);

		void WriteLine(ELogLevel logLevel, string message);
	}
}
