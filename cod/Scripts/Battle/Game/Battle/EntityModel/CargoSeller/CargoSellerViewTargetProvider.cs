using Game.Battle.BattleScreenContentDirectory.Localization;
using Game.Battle.Entities.CargoSeller;
using Game.Battle.Target;
using Game.Global;
using Game.Targets;
using Models.Models.Settlement;
using Models.References.CargoSeller;
using Models.References.Realm;

namespace Game.Battle.EntityModel.CargoSeller
{
	public class CargoSellerViewTargetProvider : TargetProvider
	{
		private readonly LocationCargoSellerDescription _locationCargoSellerDescription;

		private readonly CargoSellerTargetActions _targetActions;

		private readonly IBattleEntitiesModel _battleEntitiesModel;

		private readonly UnavailableTargetActionsKeys _unavailableKeys;

		private readonly GlobalModel _globalModel;

		private readonly SettlementModel _settlementModel;

		private readonly SectorDescription _locationSector;

		public CargoSellerViewTargetProvider(LocationCargoSellerDescription locationCargoSellerDescription, CargoSellerTargetActions targetActions, IBattleEntitiesModel battleEntitiesModel, UnavailableTargetActionsKeys unavailableKeys, GlobalModel globalModel, SettlementModel settlementModel, SectorDescription locationSector)
		{
		}

		protected override ITargetAction GetTargetAction()
		{
			return null;
		}
	}
}
