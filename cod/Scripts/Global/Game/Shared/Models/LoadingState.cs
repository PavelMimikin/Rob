namespace Game.Shared.Models
{
	public enum LoadingState
	{
		None = 0,
		Loading = 1,
		Loaded = 2,
		WaitReady = 3,
		CreateUpdater = 4,
		WaitForUpdater = 5,
		Done = 6,
		WaitData = 7,
		Maintenance = 8,
		Ban = 9,
		SkipLoadingScreen = 10,
		WaitForBattleUpdates = 11
	}
}
