using Core;
using Core.Updater;
using Framework.Replication.Data.Dictionary;
using Models.Data.Settlement.CargoOpenWorkbench;
using Models.Models.CargoOpenWorkbench;
using Models.Models.CargoWorkbenches;
using Models.Models.PhysicsScene;
using Models.Models.WorldEntities;
using Models.References.Builder;
using Models.References.CargoOpenWorkbench;
using Models.References.CargoWorkbench;
using Models.References.Location;

namespace Game.Battle.SettlementBuilder
{
	public class CargoOpenWorkbenchModelUpdater : IUpdater
	{
		private readonly PhysicsSceneModel _physicsSceneModel;

		private readonly WorldEntitiesModel _worldEntitiesModel;

		private readonly DictionaryData<PlotBuildingCargoWorkbenchSlotDescription, CargoOpenWorkbenchData> _workbenchesData;

		private readonly CargoWorkbenchesModel<CargoOpenWorkbenchModel> _cargoOpenWorkbenchesModel;

		private readonly OutbuildingSlotDescription _outbuildingSlotDescription;

		private readonly PlotBuildingCargoWorkbenchSlotDescription _plotBuildingCargoWorkbenchSlotDescription;

		private readonly OrientedPoint _cargoWorkbenchPoint;

		private readonly CargoOpenWorkbenchEntityIds _cargoOpenWorkbenchEntityIds;

		private CargoOpenWorkbenchDescription _description;

		private CargoOpenWorkbenchData _workbenchData;

		public CargoOpenWorkbenchModelUpdater(PhysicsSceneModel physicsSceneModel, WorldEntitiesModel worldEntitiesModel, DictionaryData<PlotBuildingCargoWorkbenchSlotDescription, CargoOpenWorkbenchData> workbenchesData, CargoWorkbenchesModel<CargoOpenWorkbenchModel> cargoOpenWorkbenchesModel, OutbuildingSlotDescription outbuildingSlotDescription, PlotBuildingCargoWorkbenchSlotDescription plotBuildingCargoWorkbenchSlotDescription, OrientedPoint cargoWorkbenchPoint, CargoOpenWorkbenchEntityIds cargoOpenWorkbenchEntityIds, IRegisterDisposable registerDisposable)
		{
		}

		public void Update()
		{
		}

		private void Create(CargoOpenWorkbenchDescription description, CargoOpenWorkbenchData workbenchData)
		{
		}

		private void Destroy()
		{
		}

		private CargoOpenWorkbenchDescription GetCargoWorkbenchDescription()
		{
			return null;
		}
	}
}
