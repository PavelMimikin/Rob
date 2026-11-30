using System.Diagnostics;

namespace Tripolygon.UModeler.Loggings
{
	public static class UMLoggerUtility
	{
		public static string LogPath
		{
			get
			{
				return null;
			}
		}

		public static bool CanUse(string[] tags)
		{
			return false;
		}

		public static object GenerateMessage(object message, string[] tags)
		{
			return null;
		}

		public static string ExtractFormattedStackTrace(StackTrace stackTrace, string projectPath)
		{
			return null;
		}
	}
}
