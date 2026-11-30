using System.Reflection;

namespace Tripolygon.UModeler.Loggings.Appenders
{
	public sealed class UnityLogAppender : ILogAppender
	{
		private static readonly MethodInfo debugMethod;

		private static readonly MethodInfo errorMethod;

		private static readonly MethodInfo warningMethod;

		private readonly string projectPath;

		public static bool CanSupport
		{
			get
			{
				return false;
			}
		}

		static UnityLogAppender()
		{
		}

		public UnityLogAppender(string projectPath)
		{
		}

		private static MethodInfo GetMethodInfo(UMLogLevel logLevel)
		{
			return null;
		}

		private static void PrintExceptionInfo(UMLogInfo logInfo, AppendContext appendContext, string projectPath)
		{
		}

		private static void PrintLogInfo(UMLogInfo logInfo, AppendContext appendContext, string projectPath)
		{
		}

		private static string GetExceptionString(string text, string projectPath)
		{
			return null;
		}

		private static string GetString(string text, string projectPath)
		{
			return null;
		}

		void ILogAppender.Append(UMLogInfo logInfo, AppendContext appendContext)
		{
		}
	}
}
