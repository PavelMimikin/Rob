using Core;
using Core.Updater;
using Game.Global;
using Game.Global.Localization;
using Game.Locations;
using Game.Targets;
using Models.References;
using Network.Connections;

namespace Game.Battle.EntityModel.CargoSeller
{
	public class PlayerCargoSellerUpdater : IUpdater
	{
		private readonly IUpdater _updaters;

		public PlayerCargoSellerUpdater(IRoomConnections roomConnections, ITargetSubsystem targetSubsystem, BattleModel battleModel, LocationScreenViewModel locationScreenViewModel, BattleScreenContent battleScreenContent, GlobalModel globalModel, GlobalLocalizationKeys globalLocalizationKeys, BattleModeDescription battleMode, InputActions inputActions, IRegisterDisposable registerDisposable)
		{
		}

		public void Update()
		{
		}
	}
}
