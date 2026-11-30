using DevToDev.Core.External.Modules.Logging;

namespace DevToDev.Core.Internal.Modules.Logging
{
	internal class LoggingModule : ILoggingModule
	{
		public ELogLevel LogLevel
		{
			get
			{
				return ELogLevel.Unknown;
			}
			set
			{
			}
		}
	}
}
