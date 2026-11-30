using Game.Battle.Entities.Plot.VehicleBench;
using Models.Inventory.ItemActionModel;
using Models.Models.BattleCharacter;
using Models.Models.WorldEntities;
using UnityEngine.Pool;

namespace Game.Battle.Inventory
{
	public class CachedItemActionModel
	{
		private readonly BattleCharacterModel _model;

		private readonly ObjectPool<InventoryItemActionModel> _inventoryPool;

		private readonly ObjectPool<EquipItemActionModel> _equipPool;

		private readonly ObjectPool<PocketItemActionModel> _pocketPool;

		private readonly ObjectPool<ExternalInventoryItemActionModel> _externalInventoryPool;

		private readonly ObjectPool<BuilderItemActionModel> _builderItemActionModel;

		private readonly ObjectPool<HoodItemActionModel> _hoodItemActionModel;

		private readonly ObjectPool<VehicleBenchItemActionModel> _vehicleItemActionModel;

		private readonly ObjectPool<CopSalaryItemActionModel> _copSalaryItemActionModel;

		private readonly WorldEntitiesModel _worldEntitiesModel;

		private readonly InventoryModels _inventoryModels;

		public CachedItemActionModel(BattleCharacterModel model, WorldEntitiesModel worldEntitiesModel, InventoryModels inventoryModels)
		{
		}

		public bool TryGetItemActionModel(IItemMoveContext itemMoveContext, out IItemActionModel model)
		{
			model = null;
			return false;
		}

		public bool TryGetItemActionModel(IItemMoveContext fromContext, out IItemActionModel fromModel, IItemMoveContext toContext, out IItemActionModel toModel)
		{
			fromModel = null;
			toModel = null;
			return false;
		}

		public bool TryGetItemActionModel(IItemMoveContext firstFromContext, out IItemActionModel firstFromModel, IItemMoveContext firstToContext, out IItemActionModel firstToModel, IItemMoveContext secondFromContext, out IItemActionModel secondFromModel)
		{
			firstFromModel = null;
			firstToModel = null;
			secondFromModel = null;
			return false;
		}

		public void Release(IItemActionModel model)
		{
		}

		public void Release(params IItemActionModel[] models)
		{
		}

		private static InventoryItemActionModel CreateInventoryItemActionModel()
		{
			return null;
		}

		private static EquipItemActionModel CreateEquipItemActionModel()
		{
			return null;
		}

		private static PocketItemActionModel CreatePocketItemActionModel()
		{
			return null;
		}

		private static ExternalInventoryItemActionModel CreateExternalInventoryItemActionModel()
		{
			return null;
		}

		private static CopSalaryItemActionModel CreateCopSalaryItemActionModel()
		{
			return null;
		}

		private static BuilderItemActionModel CreateBuilderItemActionModel()
		{
			return null;
		}

		private static HoodItemActionModel CreateHoodItemActionModel()
		{
			return null;
		}

		private static VehicleBenchItemActionModel CreateVehicleBenchItemActionModel()
		{
			return null;
		}
	}
}
