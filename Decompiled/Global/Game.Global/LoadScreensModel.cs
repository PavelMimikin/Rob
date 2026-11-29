using Game.Shared;

namespace Game.Global;

public class LoadScreensModel
{
	public StartGameLoadScreen StartGameLoadScreen { get; }

	public MainMenuLoadScreen MainMenuLoadScreen { get; }

	public RealmLoadScreen RealmLoadScreen { get; }

	public BattleLoadScreen BattleLoadScreen { get; }

	public BattleLoadScreen FirstTimePrisonLoadScreen { get; }
}
