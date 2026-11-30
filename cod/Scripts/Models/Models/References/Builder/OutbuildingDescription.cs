using System;
using System.Collections.Generic;
using System.Numerics;
using System.Runtime.CompilerServices;
using Models.MathUtils;
using Models.References.CargoChargeWorkbench;
using Models.References.CargoWorkbench;
using Models.References.Colliders;
using Models.References.Door;
using Models.References.FirstAidCabinet;
using Models.References.Interact;
using Models.References.Inventory;
using Models.References.KinematicObject;
using Models.References.Plot;
using Models.References.Shelving;
using Models.References.Storage;
using Models.References.Water;
using Models.References.Water.Plot;
using Models.Utils.EnumItem;
using References.Attributes;

namespace Models.References.Builder
{
	[System.Runtime.CompilerServices.NullableContext(1)]
	[System.Runtime.CompilerServices.Nullable(0)]
	[BinarySerializable]
	public class OutbuildingDescription : MyEnumItem
	{
		[CompilerGenerated]
		private readonly CollidersDescription _003CColliders_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IReadOnlyList<OBB> _003CObbs_003Ek__BackingField;

		[CompilerGenerated]
		private readonly BoxColliderDescription[] _003CBlockingColliders_003Ek__BackingField;

		[CompilerGenerated]
		private readonly Vector3 _003CFurnitureSlotsInteractPosition_003Ek__BackingField;

		[CompilerGenerated]
		private readonly InteractDescription _003CFurnitureInteractDescription_003Ek__BackingField;

		[System.Runtime.CompilerServices.Nullable(2)]
		[CompilerGenerated]
		private readonly PlotConstructionSlotDescription _003CCollectionTableSlot_003Ek__BackingField;

		[System.Runtime.CompilerServices.Nullable(new byte[] { 2, 1 })]
		[CompilerGenerated]
		private readonly PlotGarageDescription<PlotCarSlotDescription> _003CCarGarage_003Ek__BackingField;

		[System.Runtime.CompilerServices.Nullable(new byte[] { 2, 1 })]
		[CompilerGenerated]
		private readonly PlotGarageDescription<PlotHelicopterSlotDescription> _003CHelicopterGarage_003Ek__BackingField;

		[CompilerGenerated]
		private readonly PlotDefenseBlockDescription _003CDefenseBlock_003Ek__BackingField;

		[CompilerGenerated]
		private readonly Func<InventoryItemDescription> _003CInventoryItemFunc_003Ek__BackingField;

		[CompilerGenerated]
		private readonly Lazy<IReadOnlyDictionary<StorageSlotDescription, PlotConstructionSlotDescription>> _003CStorageSlotsCollection_003Ek__BackingField;

		[CompilerGenerated]
		private readonly Lazy<IReadOnlyDictionary<ShelvingSlotDescription, PlotConstructionSlotDescription>> _003CShelvingSlotsCollection_003Ek__BackingField;

		[CompilerGenerated]
		private readonly Lazy<IReadOnlyDictionary<OutbuildingDoorSlotDescription, PlotDoorDescription>> _003CDoorsCollection_003Ek__BackingField;

		[CompilerGenerated]
		private readonly Lazy<IReadOnlyList<KinematicObjectsControllerDescription>> _003CKinematicObjectsControllersCollection_003Ek__BackingField;

		[CompilerGenerated]
		private readonly Lazy<IReadOnlyDictionary<OutbuildingPlotWaterZoneSlotDescription, WaterZoneDescription>> _003CWaterZonesCollection_003Ek__BackingField;

		[CompilerGenerated]
		private readonly Lazy<IReadOnlyDictionary<PlotBuildingCargoWorkbenchSlotDescription, CargoWorkbenchPlotConstructionSlotDescription>> _003CCargoWorkbenchSlotsCollection_003Ek__BackingField;

		[CompilerGenerated]
		private readonly Lazy<IReadOnlyDictionary<FirstAidCabinetSlotDescription, PlotFirstAidCabinetDescription>> _003CFirstAidCabinetSlotsCollection_003Ek__BackingField;

		[CompilerGenerated]
		private readonly Lazy<IReadOnlyList<PlotConstructionSlotDescription>> _003CCryptoWorkbenchSlotsCollection_003Ek__BackingField;

		[CompilerGenerated]
		private readonly Lazy<IReadOnlyList<PlotConstructionSlotDescription>> _003CCargoProductionWorkbenchSlotsCollection_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IReadOnlyList<TerrainCarveZoneDescription> _003CTerrainCarveZones_003Ek__BackingField;

		[CompilerGenerated]
		private readonly Lazy<IReadOnlyList<CargoChargeWorkbenchPlotConstructionSlotDescription>> _003CCargoChargeWorkbenchSlotsCollection_003Ek__BackingField;

		public CollidersDescription Colliders
		{
			[CompilerGenerated]
			get
			{
				return _003CColliders_003Ek__BackingField;
			}
		}

		public IReadOnlyList<OBB> Obbs
		{
			[CompilerGenerated]
			get
			{
				return _003CObbs_003Ek__BackingField;
			}
		}

		public BoxColliderDescription[] BlockingColliders
		{
			[CompilerGenerated]
			get
			{
				return _003CBlockingColliders_003Ek__BackingField;
			}
		}

		public Vector3 FurnitureSlotsInteractPosition
		{
			[CompilerGenerated]
			get
			{
				return _003CFurnitureSlotsInteractPosition_003Ek__BackingField;
			}
		}

		public InteractDescription FurnitureInteractDescription
		{
			[CompilerGenerated]
			get
			{
				return _003CFurnitureInteractDescription_003Ek__BackingField;
			}
		}

		[System.Runtime.CompilerServices.Nullable(2)]
		public PlotConstructionSlotDescription CollectionTableSlot
		{
			[System.Runtime.CompilerServices.NullableContext(2)]
			[CompilerGenerated]
			get
			{
				return _003CCollectionTableSlot_003Ek__BackingField;
			}
		}

		public bool HasCollectionTable
		{
			get
			{
				return false;
			}
		}

		[System.Runtime.CompilerServices.Nullable(new byte[] { 2, 1 })]
		public PlotGarageDescription<PlotCarSlotDescription> CarGarage
		{
			[CompilerGenerated]
			get
			{
				return _003CCarGarage_003Ek__BackingField;
			}
		}

		public bool HasCarGarage
		{
			get
			{
				return false;
			}
		}

		[System.Runtime.CompilerServices.Nullable(new byte[] { 2, 1 })]
		public PlotGarageDescription<PlotHelicopterSlotDescription> HelicopterGarage
		{
			[CompilerGenerated]
			get
			{
				return _003CHelicopterGarage_003Ek__BackingField;
			}
		}

		public bool HasHelicopterGarage
		{
			get
			{
				return false;
			}
		}

		public IReadOnlyDictionary<StorageSlotDescription, PlotConstructionSlotDescription> StorageSlots
		{
			get
			{
				return null;
			}
		}

		public IReadOnlyDictionary<ShelvingSlotDescription, PlotConstructionSlotDescription> ShelvingSlots
		{
			get
			{
				return null;
			}
		}

		public IReadOnlyDictionary<OutbuildingDoorSlotDescription, PlotDoorDescription> Doors
		{
			get
			{
				return null;
			}
		}

		public IReadOnlyList<KinematicObjectsControllerDescription> KinematicObjectsControllers
		{
			get
			{
				return null;
			}
		}

		public IReadOnlyDictionary<OutbuildingPlotWaterZoneSlotDescription, WaterZoneDescription> WaterZones
		{
			get
			{
				return null;
			}
		}

		public PlotDefenseBlockDescription DefenseBlock
		{
			[CompilerGenerated]
			get
			{
				return _003CDefenseBlock_003Ek__BackingField;
			}
		}

		public PlotBuildingDefenseSettingsDescription DefenseSettings
		{
			get
			{
				return null;
			}
		}

		public IReadOnlyDictionary<PlotBuildingCargoWorkbenchSlotDescription, CargoWorkbenchPlotConstructionSlotDescription> CargoWorkbenchSlots
		{
			get
			{
				return null;
			}
		}

		public IReadOnlyDictionary<FirstAidCabinetSlotDescription, PlotFirstAidCabinetDescription> FirstAidCabinetSlots
		{
			get
			{
				return null;
			}
		}

		public IReadOnlyList<PlotConstructionSlotDescription> CryptoWorkbenchSlots
		{
			get
			{
				return null;
			}
		}

		public IReadOnlyList<PlotConstructionSlotDescription> CargoProductionWorkbenchSlots
		{
			get
			{
				return null;
			}
		}

		public IReadOnlyList<CargoChargeWorkbenchPlotConstructionSlotDescription> CargoChargeWorkbenchSlots
		{
			get
			{
				return null;
			}
		}

		public Func<InventoryItemDescription> InventoryItemFunc
		{
			[CompilerGenerated]
			get
			{
				return _003CInventoryItemFunc_003Ek__BackingField;
			}
		}

		public Lazy<IReadOnlyDictionary<StorageSlotDescription, PlotConstructionSlotDescription>> StorageSlotsCollection
		{
			[CompilerGenerated]
			get
			{
				return _003CStorageSlotsCollection_003Ek__BackingField;
			}
		}

		public Lazy<IReadOnlyDictionary<ShelvingSlotDescription, PlotConstructionSlotDescription>> ShelvingSlotsCollection
		{
			[CompilerGenerated]
			get
			{
				return _003CShelvingSlotsCollection_003Ek__BackingField;
			}
		}

		public Lazy<IReadOnlyDictionary<OutbuildingDoorSlotDescription, PlotDoorDescription>> DoorsCollection
		{
			[CompilerGenerated]
			get
			{
				return _003CDoorsCollection_003Ek__BackingField;
			}
		}

		public Lazy<IReadOnlyList<KinematicObjectsControllerDescription>> KinematicObjectsControllersCollection
		{
			[CompilerGenerated]
			get
			{
				return _003CKinematicObjectsControllersCollection_003Ek__BackingField;
			}
		}

		public Lazy<IReadOnlyDictionary<OutbuildingPlotWaterZoneSlotDescription, WaterZoneDescription>> WaterZonesCollection
		{
			[CompilerGenerated]
			get
			{
				return _003CWaterZonesCollection_003Ek__BackingField;
			}
		}

		public Lazy<IReadOnlyDictionary<PlotBuildingCargoWorkbenchSlotDescription, CargoWorkbenchPlotConstructionSlotDescription>> CargoWorkbenchSlotsCollection
		{
			[CompilerGenerated]
			get
			{
				return _003CCargoWorkbenchSlotsCollection_003Ek__BackingField;
			}
		}

		public Lazy<IReadOnlyDictionary<FirstAidCabinetSlotDescription, PlotFirstAidCabinetDescription>> FirstAidCabinetSlotsCollection
		{
			[CompilerGenerated]
			get
			{
				return _003CFirstAidCabinetSlotsCollection_003Ek__BackingField;
			}
		}

		public Lazy<IReadOnlyList<PlotConstructionSlotDescription>> CryptoWorkbenchSlotsCollection
		{
			[CompilerGenerated]
			get
			{
				return _003CCryptoWorkbenchSlotsCollection_003Ek__BackingField;
			}
		}

		public Lazy<IReadOnlyList<PlotConstructionSlotDescription>> CargoProductionWorkbenchSlotsCollection
		{
			[CompilerGenerated]
			get
			{
				return _003CCargoProductionWorkbenchSlotsCollection_003Ek__BackingField;
			}
		}

		public IReadOnlyList<TerrainCarveZoneDescription> TerrainCarveZones
		{
			[CompilerGenerated]
			get
			{
				return _003CTerrainCarveZones_003Ek__BackingField;
			}
		}

		public Lazy<IReadOnlyList<CargoChargeWorkbenchPlotConstructionSlotDescription>> CargoChargeWorkbenchSlotsCollection
		{
			[CompilerGenerated]
			get
			{
				return _003CCargoChargeWorkbenchSlotsCollection_003Ek__BackingField;
			}
		}

		public OutbuildingDescription(string id, int index, IReadOnlyList<OBB> obbs, BoxColliderDescription[] blockingColliders, Func<InventoryItemDescription> inventoryItemFunc, Vector3 furnitureSlotsInteractPosition, InteractDescription furnitureInteractDescription, [System.Runtime.CompilerServices.Nullable(2)] PlotConstructionSlotDescription collectionTableSlot, [System.Runtime.CompilerServices.Nullable(new byte[] { 2, 1 })] PlotGarageDescription<PlotCarSlotDescription> carGarage, [System.Runtime.CompilerServices.Nullable(new byte[] { 2, 1 })] PlotGarageDescription<PlotHelicopterSlotDescription> helicopterGarage, Lazy<IReadOnlyDictionary<StorageSlotDescription, PlotConstructionSlotDescription>> storageSlotsCollection, Lazy<IReadOnlyDictionary<ShelvingSlotDescription, PlotConstructionSlotDescription>> shelvingSlotsCollection, Lazy<IReadOnlyDictionary<OutbuildingDoorSlotDescription, PlotDoorDescription>> doorsCollection, Lazy<IReadOnlyList<KinematicObjectsControllerDescription>> kinematicObjectsControllersCollection, CollidersDescription colliders, PlotDefenseBlockDescription defenseBlock, Lazy<IReadOnlyDictionary<OutbuildingPlotWaterZoneSlotDescription, WaterZoneDescription>> waterZonesCollection, Lazy<IReadOnlyDictionary<PlotBuildingCargoWorkbenchSlotDescription, CargoWorkbenchPlotConstructionSlotDescription>> cargoWorkbenchSlotsCollection, Lazy<IReadOnlyDictionary<FirstAidCabinetSlotDescription, PlotFirstAidCabinetDescription>> firstAidCabinetSlotsCollection, Lazy<IReadOnlyList<PlotConstructionSlotDescription>> cryptoWorkbenchSlotsCollection, Lazy<IReadOnlyList<PlotConstructionSlotDescription>> cargoProductionWorkbenchSlotsCollection, IReadOnlyList<TerrainCarveZoneDescription> terrainCarveZones, Lazy<IReadOnlyList<CargoChargeWorkbenchPlotConstructionSlotDescription>> cargoChargeWorkbenchSlotsCollection)
			: base(null, 0)
		{
		}

		public InventoryItemDescription GetInventoryItem()
		{
			return null;
		}
	}
}
