using System.Text;

namespace Game.ClientBuildInspector
{
	public class GameStartReporter : IClientBuildInspectorReporter
	{
		private readonly BuiltInModel _builtInModel;

		private readonly int _buildNumber;

		public string Title
		{
			get
			{
				return null;
			}
		}

		public GameStartReporter(BuiltInModel builtInModel, int buildNumber)
		{
		}

		public void Report(StringBuilder report)
		{
		}
	}
}
