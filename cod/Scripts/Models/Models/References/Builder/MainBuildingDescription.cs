using System;
using System.Collections.Generic;
using System.Numerics;
using System.Runtime.CompilerServices;
using Models.MathUtils;
using Models.References.CargoWorkbench;
using Models.References.Colliders;
using Models.References.Door;
using Models.References.FirstAidCabinet;
using Models.References.Interact;
using Models.References.Inventory;
using Models.References.KinematicObject;
using Models.References.Plot;
using Models.References.PlotContainers;
using Models.References.Shelving;
using Models.References.Storage;
using Models.References.Water;
using Models.References.Water.Plot;
using Models.References.WindowBlinds;
using Models.Utils.EnumItem;
using References.Attributes;

namespace Models.References.Builder
{
	[BinarySerializable]
	public class MainBuildingDescription : MyEnumItem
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

		[CompilerGenerated]
		private readonly PlotConstructionSlotDescription _003CCollectionTableSlot_003Ek__BackingField;

		[CompilerGenerated]
		private readonly PlotLaptopDescription _003CNpcSlot_003Ek__BackingField;

		[CompilerGenerated]
		private readonly Vector3 _003CPlanningBoardPosition_003Ek__BackingField;

		[CompilerGenerated]
		private readonly PlotGarageDescription<PlotCarSlotDescription> _003CCarGarage_003Ek__BackingField;

		[CompilerGenerated]
		private readonly PlotMoneyWorkbenchDescription _003CMoneyWorkbench_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IReadOnlyList<TerrainCarveZoneDescription> _003CTerrainCarveZones_003Ek__BackingField;

		[CompilerGenerated]
		private readonly PlotDefenseBlockDescription _003CDefenseBlock_003Ek__BackingField;

		[CompilerGenerated]
		private readonly PlotLaunderingCableDescription _003CLaunderingCable_003Ek__BackingField;

		[CompilerGenerated]
		private readonly Func<InventoryItemDescription> _003CInventoryItemFunc_003Ek__BackingField;

		[CompilerGenerated]
		private readonly Lazy<IReadOnlyDictionary<PlotBuildingCargoWorkbenchSlotDescription, CargoWorkbenchPlotConstructionSlotDescription>> _003CCargoWorkbenchSlotsCollection_003Ek__BackingField;

		[CompilerGenerated]
		private readonly Lazy<IReadOnlyDictionary<StorageSlotDescription, PlotConstructionSlotDescription>> _003CStorageSlotsCollection_003Ek__BackingField;

		[CompilerGenerated]
		private readonly Lazy<IReadOnlyDictionary<ShelvingSlotDescription, PlotConstructionSlotDescription>> _003CShelvingSlotsCollection_003Ek__BackingField;

		[CompilerGenerated]
		private readonly Lazy<IReadOnlyDictionary<MainBuildingDoorSlotDescription, PlotDoorDescription>> _003CDoorsCollection_003Ek__BackingField;

		[CompilerGenerated]
		private readonly Lazy<IReadOnlyDictionary<MainBuildingWindowBlindsSlotDescription, PlotWindowBlindsDescription>> _003CWindowBlindsCollection_003Ek__BackingField;

		[CompilerGenerated]
		private readonly Lazy<IReadOnlyDictionary<MainBuildingWindowBlindsSlotDescription, MainBuildingWindowBlindsAffectionDescription>> _003CWindowBlindsAffectionsCollection_003Ek__BackingField;

		[CompilerGenerated]
		private readonly Lazy<IReadOnlyDictionary<PlotContainerDescription, PlotContainerSlotDescription>> _003CPlotContainersCollection_003Ek__BackingField;

		[CompilerGenerated]
		private readonly Lazy<IReadOnlyList<KinematicObjectsControllerDescription>> _003CKinematicObjectsControllersCollection_003Ek__BackingField;

		[CompilerGenerated]
		private readonly Lazy<IReadOnlyDictionary<MainBuildingPlotWaterZoneSlotDescription, WaterZoneDescription>> _003CWaterZonesCollection_003Ek__BackingField;

		[CompilerGenerated]
		private readonly Lazy<IReadOnlyDictionary<FirstAidCabinetSlotDescription, PlotFirstAidCabinetDescription>> _003CFirstAidCabinetSlotsCollection_003Ek__BackingField;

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

		public PlotConstructionSlotDescription CollectionTableSlot
		{
			[CompilerGenerated]
			get
			{
				return _003CCollectionTableSlot_003Ek__BackingField;
			}
		}

		public IReadOnlyDictionary<PlotBuildingCargoWorkbenchSlotDescription, CargoWorkbenchPlotConstructionSlotDescription> CargoWorkbenchSlots
		{
			get
			{
				return null;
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

		public PlotLaptopDescription NpcSlot
		{
			[CompilerGenerated]
			get
			{
				return _003CNpcSlot_003Ek__BackingField;
			}
		}

		public Vector3 PlanningBoardPosition
		{
			[CompilerGenerated]
			get
			{
				return _003CPlanningBoardPosition_003Ek__BackingField;
			}
		}

		public PlotGarageDescription<PlotCarSlotDescription> CarGarage
		{
			[CompilerGenerated]
			get
			{
				return _003CCarGarage_003Ek__BackingField;
			}
		}

		public IReadOnlyDictionary<MainBuildingDoorSlotDescription, PlotDoorDescription> Doors
		{
			get
			{
				return null;
			}
		}

		public IReadOnlyDictionary<MainBuildingWindowBlindsSlotDescription, PlotWindowBlindsDescription> WindowBlinds
		{
			get
			{
				return null;
			}
		}

		public IReadOnlyDictionary<MainBuildingWindowBlindsSlotDescription, MainBuildingWindowBlindsAffectionDescription> WindowBlindsAffections
		{
			get
			{
				return null;
			}
		}

		public IReadOnlyDictionary<PlotContainerDescription, PlotContainerSlotDescription> PlotContainers
		{
			get
			{
				return null;
			}
		}

		public PlotMoneyWorkbenchDescription MoneyWorkbench
		{
			[CompilerGenerated]
			get
			{
				return _003CMoneyWorkbench_003Ek__BackingField;
			}
		}

		public IReadOnlyList<KinematicObjectsControllerDescription> KinematicObjectsControllers
		{
			get
			{
				return null;
			}
		}

		public IReadOnlyDictionary<MainBuildingPlotWaterZoneSlotDescription, WaterZoneDescription> WaterZones
		{
			get
			{
				return null;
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

		public IReadOnlyDictionary<FirstAidCabinetSlotDescription, PlotFirstAidCabinetDescription> FirstAidCabinetSlots
		{
			get
			{
				return null;
			}
		}

		public PlotLaunderingCableDescription LaunderingCable
		{
			[CompilerGenerated]
			get
			{
				return _003CLaunderingCable_003Ek__BackingField;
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

		public Lazy<IReadOnlyDictionary<PlotBuildingCargoWorkbenchSlotDescription, CargoWorkbenchPlotConstructionSlotDescription>> CargoWorkbenchSlotsCollection
		{
			[CompilerGenerated]
			get
			{
				return _003CCargoWorkbenchSlotsCollection_003Ek__BackingField;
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

		public Lazy<IReadOnlyDictionary<MainBuildingDoorSlotDescription, PlotDoorDescription>> DoorsCollection
		{
			[CompilerGenerated]
			get
			{
				return _003CDoorsCollection_003Ek__BackingField;
			}
		}

		public Lazy<IReadOnlyDictionary<MainBuildingWindowBlindsSlotDescription, PlotWindowBlindsDescription>> WindowBlindsCollection
		{
			[CompilerGenerated]
			get
			{
				return _003CWindowBlindsCollection_003Ek__BackingField;
			}
		}

		public Lazy<IReadOnlyDictionary<MainBuildingWindowBlindsSlotDescription, MainBuildingWindowBlindsAffectionDescription>> WindowBlindsAffectionsCollection
		{
			[CompilerGenerated]
			get
			{
				return _003CWindowBlindsAffectionsCollection_003Ek__BackingField;
			}
		}

		public Lazy<IReadOnlyDictionary<PlotContainerDescription, PlotContainerSlotDescription>> PlotContainersCollection
		{
			[CompilerGenerated]
			get
			{
				return _003CPlotContainersCollection_003Ek__BackingField;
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

		public Lazy<IReadOnlyDictionary<MainBuildingPlotWaterZoneSlotDescription, WaterZoneDescription>> WaterZonesCollection
		{
			[CompilerGenerated]
			get
			{
				return _003CWaterZonesCollection_003Ek__BackingField;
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

		public MainBuildingDescription(string id, int index, IReadOnlyList<OBB> obbs, Func<InventoryItemDescription> inventoryItemFunc, Vector3 furnitureSlotsInteractPosition, InteractDescription furnitureInteractDescription, PlotConstructionSlotDescription collectionTableSlot, Lazy<IReadOnlyDictionary<PlotBuildingCargoWorkbenchSlotDescription, CargoWorkbenchPlotConstructionSlotDescription>> cargoWorkbenchSlotsCollection, Lazy<IReadOnlyDictionary<StorageSlotDescription, PlotConstructionSlotDescription>> storageSlotsCollection, Lazy<IReadOnlyDictionary<ShelvingSlotDescription, PlotConstructionSlotDescription>> shelvingSlotsCollection, PlotLaptopDescription npcSlot, Vector3 planningBoardPosition, PlotGarageDescription<PlotCarSlotDescription> carGarage, Lazy<IReadOnlyDictionary<MainBuildingDoorSlotDescription, PlotDoorDescription>> doorsCollection, Lazy<IReadOnlyDictionary<MainBuildingWindowBlindsSlotDescription, PlotWindowBlindsDescription>> windowBlindsCollection, Lazy<IReadOnlyDictionary<MainBuildingWindowBlindsSlotDescription, MainBuildingWindowBlindsAffectionDescription>> windowBlindsAffectionsCollection, Lazy<IReadOnlyDictionary<PlotContainerDescription, PlotContainerSlotDescription>> plotContainersCollection, PlotMoneyWorkbenchDescription moneyWorkbench, Lazy<IReadOnlyList<KinematicObjectsControllerDescription>> kinematicObjectsControllersCollection, IReadOnlyList<TerrainCarveZoneDescription> terrainCarveZones, CollidersDescription colliders, PlotDefenseBlockDescription defenseBlock, Lazy<IReadOnlyDictionary<MainBuildingPlotWaterZoneSlotDescription, WaterZoneDescription>> waterZonesCollection, Lazy<IReadOnlyDictionary<FirstAidCabinetSlotDescription, PlotFirstAidCabinetDescription>> firstAidCabinetSlotsCollection, PlotLaunderingCableDescription launderingCable)
			: base(null, 0)
		{
		}

		public InventoryItemDescription GetInventoryItem()
		{
			return null;
		}
	}
}
