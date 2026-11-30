using DevToDev.Core.External.Modules.Logging;

namespace DevToDev.Core.Internal.Logs
{
	internal delegate void LogMessageHandler(ELogLevel logLevel, object sender, string message);
}
