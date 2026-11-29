using References.Attributes;

namespace Models.References.MainMenuExit;

[BinarySerializable]
public class MainMenuExitConfig
{
	public long ExitTimeByAfk { get; }

	public long ExitTimeInsideEnemyPlot { get; }

	public MainMenuExitConfig(long exitTimeByAfk, long exitTimeInsideEnemyPlot)
	{
	}
}
