namespace Game.Shared.Models;

public enum LoadingState
{
	None,
	Loading,
	Loaded,
	WaitReady,
	CreateUpdater,
	WaitForUpdater,
	Done,
	WaitData,
	Maintenance,
	Ban,
	SkipLoadingScreen,
	WaitForBattleUpdates
}
