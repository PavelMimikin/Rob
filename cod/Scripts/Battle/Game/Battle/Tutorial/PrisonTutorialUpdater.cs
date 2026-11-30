using Core.Updater;
using Game.Battle.Target;
using Game.Global.Models;
using Game.Global.Reputation;
using Game.Global.Tattoo.Dialog;
using Game.Global.Tutorial;
using Game.Locations;
using Models.References;

namespace Game.Battle.Tutorial
{
	public class PrisonTutorialUpdater : IUpdater
	{
		private readonly IUpdater _updater;

		public PrisonTutorialUpdater(TutorialModel tutorialModel, RegionUserModel regionUserModel, BattleModel battleModel, BattleModeDescription battleMode, TargetSubsystemFilters targetSubsystemFilters, LocationScreenViewModel locationScreenViewModel, ReputationDialogModel reputationDialogModel, TattooUnlockDialogModel tattooUnlockDialogModel, ImprisonmentAwardClaimStateModel claimStateModel)
		{
		}

		public void Update()
		{
		}
	}
}
