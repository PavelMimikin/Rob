using System.Text;

namespace Game.ClientBuildInspector
{
	public interface IClientBuildInspectorReporter
	{
		string Title { get; }

		void Report(StringBuilder report);
	}
}
