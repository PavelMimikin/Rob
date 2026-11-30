using System.Text;

namespace Game.ClientBuildInspector
{
	public class UnityLogReporter : IClientBuildInspectorReporter
	{
		private const long _maxLogBytes = 5242880L;

		public string Title
		{
			get
			{
				return null;
			}
		}

		public void Report(StringBuilder report)
		{
		}

		private static void ReportLog(StringBuilder report, string path)
		{
		}
	}
}
