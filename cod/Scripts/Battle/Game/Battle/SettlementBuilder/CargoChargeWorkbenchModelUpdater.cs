using Core.Pool;
using Core.Updater;
using Framework.Replication.Data.Dictionary;
using Models.Data.Settlement.CargoChargeWorkbench;
using Models.Models.CargoChargeWorkbenches;
using Models.Models.PhysicsScene;
using Models.Models.WorldEntities;
using Models.References;
using Models.References.Builder;
using Models.References.CargoChargeWorkbench;
using Models.References.Location;

namespace Game.Battle.SettlementBuilder
{
	public class CargoChargeWorkbenchModelUpdater : UpdaterPoolItem, IUpdater
	{
		private PlotSlotDescription _plotSlotDescription;

		private OutbuildingSlotDescription _outbuildingSlotDescription;

		private PlotBuildingCargoChargeWorkbenchSlotDescription _slot;

		private DictionaryData<PlotBuildingCargoChargeWorkbenchSlotDescription, CargoChargeWorkbenchData> _data;

		private CargoChargeWorkbenchesModel _model;

		private CargoChargeWorkbenchEntityIds _entityIds;

		private OrientedPoint _orientedPoint;

		private PhysicsSceneModel _physicsSceneModel;

		private WorldEntitiesModel _worldEntitiesModel;

		private CargoChargeWorkbenchDescription _description;

		private CargoChargeWorkbenchData _workbenchData;

		public CargoChargeWorkbenchModelUpdater Init(PlotSlotDescription plotSlotDescription, OutbuildingSlotDescription outbuildingSlotDescription, PlotBuildingCargoChargeWorkbenchSlotDescription slot, DictionaryData<PlotBuildingCargoChargeWorkbenchSlotDescription, CargoChargeWorkbenchData> data, CargoChargeWorkbenchesModel model, CargoChargeWorkbenchEntityIds entityIds, OrientedPoint orientedPoint, PhysicsSceneModel physicsSceneModel, WorldEntitiesModel worldEntitiesModel)
		{
			return null;
		}

		protected override void Dispose()
		{
		}

		protected override void OnUpdate()
		{
		}

		private void Create(CargoChargeWorkbenchDescription description, CargoChargeWorkbenchData workbenchData)
		{
		}

		private void Destroy()
		{
		}

		private CargoChargeWorkbenchDescription GetDescription()
		{
			return null;
		}

		void IUpdater.Update()
		{
		}
	}
}
