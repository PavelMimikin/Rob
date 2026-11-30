namespace Tripolygon.UModeler.Loggings.Appenders
{
	public sealed class FileAppender : ILogAppender
	{
		private readonly string projectPath;

		private readonly string fileName;

		public UMLogLevel Level { get; set; }

		public FileAppender(string projectPath, string fileName)
		{
		}

		private void PrintExceptionInfo(UMLogInfo logInfo, AppendContext appendContext, string projectPath)
		{
		}

		private void PrintLogInfo(UMLogInfo logInfo, AppendContext appendContext)
		{
		}

		void ILogAppender.Append(UMLogInfo logInfo, AppendContext appendContext)
		{
		}
	}
}
