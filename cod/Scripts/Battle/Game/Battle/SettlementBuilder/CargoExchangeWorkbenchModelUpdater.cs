using Core;
using Core.Updater;
using Framework.Replication.Data.Dictionary;
using Models.Data.Settlement.CargoExchangeWorkbench;
using Models.Models.CargoExchangeWorkbench;
using Models.Models.CargoWorkbenches;
using Models.Models.PhysicsScene;
using Models.Models.WorldEntities;
using Models.References.Builder;
using Models.References.CargoExchangeWorkbench;
using Models.References.CargoWorkbench;
using Models.References.Location;

namespace Game.Battle.SettlementBuilder
{
	public class CargoExchangeWorkbenchModelUpdater : IUpdater
	{
		private readonly PhysicsSceneModel _physicsSceneModel;

		private readonly WorldEntitiesModel _worldEntitiesModel;

		private readonly DictionaryData<PlotBuildingCargoWorkbenchSlotDescription, CargoExchangeWorkbenchData> _cargoExchangeWorkbenchesData;

		private readonly CargoWorkbenchesModel<CargoExchangeWorkbenchModel> _cargoExchangeWorkbenchesModel;

		private readonly OutbuildingSlotDescription _outbuildingSlotDescription;

		private readonly PlotBuildingCargoWorkbenchSlotDescription _plotBuildingCargoWorkbenchSlotDescription;

		private readonly OrientedPoint _cargoWorkbenchPoint;

		private readonly CargoExchangeWorkbenchEntityIds _cargoExchangeWorkbenchEntityIds;

		private CargoExchangeWorkbenchDescription _description;

		private CargoExchangeWorkbenchData _workbenchData;

		public CargoExchangeWorkbenchModelUpdater(PhysicsSceneModel physicsSceneModel, WorldEntitiesModel worldEntitiesModel, DictionaryData<PlotBuildingCargoWorkbenchSlotDescription, CargoExchangeWorkbenchData> cargoExchangeWorkbenchesData, CargoWorkbenchesModel<CargoExchangeWorkbenchModel> cargoExchangeWorkbenchesModel, OutbuildingSlotDescription outbuildingSlotDescription, PlotBuildingCargoWorkbenchSlotDescription plotBuildingCargoWorkbenchSlotDescription, OrientedPoint cargoWorkbenchPoint, CargoExchangeWorkbenchEntityIds cargoExchangeWorkbenchEntityIds, IRegisterDisposable registerDisposable)
		{
		}

		public void Update()
		{
		}

		private void Create(CargoExchangeWorkbenchDescription description, CargoExchangeWorkbenchData workbenchData)
		{
		}

		private void Destroy()
		{
		}

		private CargoExchangeWorkbenchDescription GetCargoExchangeWorkbenchDescription()
		{
			return null;
		}
	}
}
