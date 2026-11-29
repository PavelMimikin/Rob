using System.Text;

namespace Game.ClientBuildInspector;

public class PlayerInfoReporter : IClientBuildInspectorReporter
{
	private readonly Game _game;

	public string Title => null;

	public PlayerInfoReporter(Game game)
	{
	}

	public void Report(StringBuilder report)
	{
	}
}
