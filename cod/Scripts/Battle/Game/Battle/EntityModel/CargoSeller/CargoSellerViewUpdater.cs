using Core;
using Core.Updater;
using Game.Global;
using Game.Global.Localization;
using Game.Targets;
using Models.References.CargoSeller;
using Network.Connections;

namespace Game.Battle.EntityModel.CargoSeller
{
	public class CargoSellerViewUpdater : IUpdater
	{
		private readonly IUpdater _updater;

		public CargoSellerViewUpdater(IRoomConnections roomConnections, BattleModel battleModel, ITargetSubsystem targetSubsystem, BattleScreenContent battleScreenContent, CargoSellerView view, GlobalModel globalModel, GlobalLocalizationKeys globalLocalizationKeys, LocationCargoSellerDescription locationCargoSellerDescription, InputActions inputActions, IRegisterDisposable registerDisposable)
		{
		}

		public void Update()
		{
		}
	}
}
