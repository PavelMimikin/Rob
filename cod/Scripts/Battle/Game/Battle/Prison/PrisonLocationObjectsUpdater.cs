using Core;
using Core.Updater;
using Game.Battle.Prison.Escape;
using Game.Battle.Prison.Tattoo.Master;
using Game.Common;
using Game.Global;
using Game.Global.Reputation;
using Game.Locations;
using Game.Shared;
using Game.Targets;
using Models.References.Prison;
using Models.References.Tattoo;

namespace Game.Battle.Prison
{
	public class PrisonLocationObjectsUpdater : IUpdater
	{
		private readonly NetworkStatusModel _networkStatusModel;

		private readonly IUpdater _updaters;

		public PrisonLocationObjectsUpdater(GlobalModel globalModel, BattleModel battleModel, GlobalScreenContent globalScreenContent, BattleScreenContent battleScreenContent, NetworkStatusModel networkStatusModel, ITargetSubsystem targetSubsystem, LocationScreenViewModel locationScreenViewModel, ReputationNewAwardModel reputationNewAwardModel, IRegisterDisposable registerDisposable)
		{
		}

		public void Update()
		{
		}

		private void RegisterPrisonEscapeView(GlobalModel globalModel, BattleModel battleModel, BattleScreenContent battleScreenContent, PrisonEscapeView view, LocationPrisonEscapeDescription prisonEscapeDescription, ITargetSubsystem targetSubsystem, LocalizationKeys localizationKeys, IRegisterDisposable registerDisposable)
		{
		}

		private void RegisterTattooUnlockView(GlobalModel globalModel, BattleModel battleModel, GlobalScreenContent globalScreenContent, BattleScreenContent battleScreenContent, TattooMasterView view, LocationTattooUnlockDescription tattooUnlockDescription, ITargetSubsystem targetSubsystem, LocalizationKeys localizationKeys, IRegisterDisposable registerDisposable)
		{
		}
	}
}
