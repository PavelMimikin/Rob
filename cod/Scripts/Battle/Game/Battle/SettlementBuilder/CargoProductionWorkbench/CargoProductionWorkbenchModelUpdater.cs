using System.Collections.Generic;
using Core;
using Core.Updater;
using Framework.Replication.Data.Dictionary;
using Models.Data.Settlement.CargoProductionWorkbench;
using Models.Models.CargoProductionWorkbench;
using Models.Models.PhysicsScene;
using Models.Models.WorldEntities;
using Models.References;
using Models.References.Builder;
using Models.References.CargoProductionWorkbench;
using Models.References.Location;

namespace Game.Battle.SettlementBuilder.CargoProductionWorkbench
{
	public class CargoProductionWorkbenchModelUpdater : IUpdater
	{
		private readonly PlotSlotDescription _plotSlot;

		private readonly OutbuildingSlotDescription _outbuildingSlot;

		private readonly CargoProductionWorkbenchSlotDescription _slot;

		private readonly DictionaryData<CargoProductionWorkbenchSlotDescription, CargoProductionWorkbenchData> _data;

		private readonly Dictionary<CargoProductionWorkbenchSlotDescription, CargoProductionWorkbenchModel> _model;

		private readonly CargoProductionWorkbenchEntityIds _entityIds;

		private readonly OrientedPoint _orientedPoint;

		private readonly PhysicsSceneModel _physicsSceneModel;

		private readonly WorldEntitiesModel _worldEntitiesModel;

		private CargoProductionWorkbenchDescription _description;

		private CargoProductionWorkbenchData _workbenchData;

		public CargoProductionWorkbenchModelUpdater(PlotSlotDescription plotSlot, OutbuildingSlotDescription outbuildingSlot, CargoProductionWorkbenchSlotDescription slot, DictionaryData<CargoProductionWorkbenchSlotDescription, CargoProductionWorkbenchData> data, Dictionary<CargoProductionWorkbenchSlotDescription, CargoProductionWorkbenchModel> model, CargoProductionWorkbenchEntityIds entityIds, OrientedPoint orientedPoint, PhysicsSceneModel physicsSceneModel, WorldEntitiesModel worldEntitiesModel, IRegisterDisposable registerDisposable)
		{
		}

		public void Update()
		{
		}

		private void Create(CargoProductionWorkbenchDescription description, CargoProductionWorkbenchData workbenchData)
		{
		}

		private void Destroy()
		{
		}

		private CargoProductionWorkbenchDescription GetDescription()
		{
			return null;
		}
	}
}
