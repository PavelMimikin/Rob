using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Models.Data.Settlement.Builder;
using Models.Models.BuilderDoor;
using Models.Models.CargoExchangeWorkbench;
using Models.Models.CargoOpenWorkbench;
using Models.Models.CargoWorkbenches;
using Models.Models.CollectionTableModel;
using Models.Models.DefenseBlock;
using Models.Models.DescriptionModel;
using Models.Models.DestroyMainBuilding;
using Models.Models.FirstAidCabinet;
using Models.Models.InitializeMainBuilding;
using Models.Models.LaunderingCable;
using Models.Models.MoneyWorkbenchModel;
using Models.Models.Plot;
using Models.Models.PlotBuildingKinematicEntities;
using Models.Models.PlotCarGarage;
using Models.Models.PlotContainer;
using Models.Models.PrimitiveModel;
using Models.Models.Shelving;
using Models.Models.StorageBox;
using Models.Models.WaterZone;
using Models.Models.WindowBlinds;
using Models.Physics.PhysicsBodies;
using Models.References.Builder;
using Models.References.Collection;
using Models.References.Door;
using Models.References.FirstAidCabinet;
using Models.References.PlotContainers;
using Models.References.Shelving;
using Models.References.Storage;
using Models.References.Water.Plot;
using Models.References.WindowBlinds;
using Models.Utils.Data.Colliders;

namespace Models.Models.MainBuildingModel
{
	public class MainBuildingModel : IMainBuildingModel
	{
		[CompilerGenerated]
		private readonly DescriptionModel<LocationMainBuildingDescription> _003CDescriptionModel_003Ek__BackingField;

		[CompilerGenerated]
		private readonly InitializeMainBuildingModel _003CInitializeModel_003Ek__BackingField;

		[CompilerGenerated]
		private readonly DestroyMainBuildingModel _003CDestroyModel_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveModel<CollectionTableDescription> _003CCollectionTableSlot_003Ek__BackingField;

		[CompilerGenerated]
		private readonly ICollectionTableModel _003CCollectionTableModel_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IReadOnlyDictionary<StorageSlotDescription, IPrimitiveModel<StorageDescription>> _003CStorageSlots_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IReadOnlyDictionary<StorageSlotDescription, StorageBoxModel> _003CStorages_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IReadOnlyDictionary<ShelvingSlotDescription, IPrimitiveModel<ShelvingDescription>> _003CShelvingSlots_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IReadOnlyDictionary<ShelvingSlotDescription, ShelvingModel> _003CShelvings_003Ek__BackingField;

		[CompilerGenerated]
		private readonly PlotCarGarageModel _003CCarGarage_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IMoneyWorkbenchModel _003CMoneyWorkbench_003Ek__BackingField;

		[CompilerGenerated]
		private readonly List<PhysicsBodyId> _003CBlockingCollidersBodies_003Ek__BackingField;

		[CompilerGenerated]
		private readonly CollidersIdData _003CCollidersIdData_003Ek__BackingField;

		[CompilerGenerated]
		private readonly PlotBuildingKinematicEntitiesModel _003CBuildingKinematicEntitiesModel_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IReadOnlyDictionary<MainBuildingDoorSlotDescription, BuilderDoorModel> _003CDoors_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IReadOnlyDictionary<MainBuildingWindowBlindsSlotDescription, WindowBlindsModel> _003CWindowBlinds_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IReadOnlyDictionary<PlotContainerDescription, PlotContainerModel> _003CPlotContainers_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IReadOnlyDictionary<MainBuildingPlotWaterZoneSlotDescription, WaterZoneModel> _003CWaterZones_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveModel<bool> _003CBlockingColliderFlagModel_003Ek__BackingField;

		[CompilerGenerated]
		private readonly DefenseBlockPublicModel _003CDefenseBlockPublicModel_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IReadOnlyDictionary<FirstAidCabinetSlotDescription, IPrimitiveModel<FirstAidCabinetDescription>> _003CFirstAidCabinetSlots_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IReadOnlyDictionary<FirstAidCabinetSlotDescription, FirstAidCabinetModel> _003CFirstAidCabinets_003Ek__BackingField;

		[CompilerGenerated]
		private readonly CargoWorkbenchesModel<CargoOpenWorkbenchModel> _003CCargoOpenWorkbenchesModel_003Ek__BackingField;

		[CompilerGenerated]
		private readonly CargoWorkbenchesModel<CargoExchangeWorkbenchModel> _003CCargoExchangeWorkbenchesModel_003Ek__BackingField;

		[CompilerGenerated]
		private readonly LaunderingCableModel _003CLaunderingCableModel_003Ek__BackingField;

		public DescriptionModel<LocationMainBuildingDescription> DescriptionModel
		{
			[CompilerGenerated]
			get
			{
				return _003CDescriptionModel_003Ek__BackingField;
			}
		}

		public InitializeMainBuildingModel InitializeModel
		{
			[CompilerGenerated]
			get
			{
				return _003CInitializeModel_003Ek__BackingField;
			}
		}

		public DestroyMainBuildingModel DestroyModel
		{
			[CompilerGenerated]
			get
			{
				return _003CDestroyModel_003Ek__BackingField;
			}
		}

		public IPrimitiveModel<CollectionTableDescription> CollectionTableSlot
		{
			[CompilerGenerated]
			get
			{
				return _003CCollectionTableSlot_003Ek__BackingField;
			}
		}

		public ICollectionTableModel CollectionTableModel
		{
			[CompilerGenerated]
			get
			{
				return _003CCollectionTableModel_003Ek__BackingField;
			}
		}

		public IReadOnlyDictionary<StorageSlotDescription, IPrimitiveModel<StorageDescription>> StorageSlots
		{
			[CompilerGenerated]
			get
			{
				return _003CStorageSlots_003Ek__BackingField;
			}
		}

		public IReadOnlyDictionary<StorageSlotDescription, StorageBoxModel> Storages
		{
			[CompilerGenerated]
			get
			{
				return _003CStorages_003Ek__BackingField;
			}
		}

		public IReadOnlyDictionary<ShelvingSlotDescription, IPrimitiveModel<ShelvingDescription>> ShelvingSlots
		{
			[CompilerGenerated]
			get
			{
				return _003CShelvingSlots_003Ek__BackingField;
			}
		}

		public IReadOnlyDictionary<ShelvingSlotDescription, ShelvingModel> Shelvings
		{
			[CompilerGenerated]
			get
			{
				return _003CShelvings_003Ek__BackingField;
			}
		}

		public PlotCarGarageModel CarGarage
		{
			[CompilerGenerated]
			get
			{
				return _003CCarGarage_003Ek__BackingField;
			}
		}

		public IMoneyWorkbenchModel MoneyWorkbench
		{
			[CompilerGenerated]
			get
			{
				return _003CMoneyWorkbench_003Ek__BackingField;
			}
		}

		public List<PhysicsBodyId> BlockingCollidersBodies
		{
			[CompilerGenerated]
			get
			{
				return _003CBlockingCollidersBodies_003Ek__BackingField;
			}
		}

		public CollidersIdData CollidersIdData
		{
			[CompilerGenerated]
			get
			{
				return _003CCollidersIdData_003Ek__BackingField;
			}
		}

		public PlotBuildingKinematicEntitiesModel BuildingKinematicEntitiesModel
		{
			[CompilerGenerated]
			get
			{
				return _003CBuildingKinematicEntitiesModel_003Ek__BackingField;
			}
		}

		public IReadOnlyDictionary<MainBuildingDoorSlotDescription, BuilderDoorModel> Doors
		{
			[CompilerGenerated]
			get
			{
				return _003CDoors_003Ek__BackingField;
			}
		}

		public IReadOnlyDictionary<MainBuildingWindowBlindsSlotDescription, WindowBlindsModel> WindowBlinds
		{
			[CompilerGenerated]
			get
			{
				return _003CWindowBlinds_003Ek__BackingField;
			}
		}

		public IReadOnlyDictionary<PlotContainerDescription, PlotContainerModel> PlotContainers
		{
			[CompilerGenerated]
			get
			{
				return _003CPlotContainers_003Ek__BackingField;
			}
		}

		public IReadOnlyDictionary<MainBuildingPlotWaterZoneSlotDescription, WaterZoneModel> WaterZones
		{
			[CompilerGenerated]
			get
			{
				return _003CWaterZones_003Ek__BackingField;
			}
		}

		public IPrimitiveModel<bool> BlockingColliderFlagModel
		{
			[CompilerGenerated]
			get
			{
				return _003CBlockingColliderFlagModel_003Ek__BackingField;
			}
		}

		public DefenseBlockPublicModel DefenseBlockPublicModel
		{
			[CompilerGenerated]
			get
			{
				return _003CDefenseBlockPublicModel_003Ek__BackingField;
			}
		}

		public IReadOnlyDictionary<FirstAidCabinetSlotDescription, IPrimitiveModel<FirstAidCabinetDescription>> FirstAidCabinetSlots
		{
			[CompilerGenerated]
			get
			{
				return _003CFirstAidCabinetSlots_003Ek__BackingField;
			}
		}

		public IReadOnlyDictionary<FirstAidCabinetSlotDescription, FirstAidCabinetModel> FirstAidCabinets
		{
			[CompilerGenerated]
			get
			{
				return _003CFirstAidCabinets_003Ek__BackingField;
			}
		}

		public CargoWorkbenchesModel<CargoOpenWorkbenchModel> CargoOpenWorkbenchesModel
		{
			[CompilerGenerated]
			get
			{
				return _003CCargoOpenWorkbenchesModel_003Ek__BackingField;
			}
		}

		public CargoWorkbenchesModel<CargoExchangeWorkbenchModel> CargoExchangeWorkbenchesModel
		{
			[CompilerGenerated]
			get
			{
				return _003CCargoExchangeWorkbenchesModel_003Ek__BackingField;
			}
		}

		public LaunderingCableModel LaunderingCableModel
		{
			[CompilerGenerated]
			get
			{
				return _003CLaunderingCableModel_003Ek__BackingField;
			}
		}

		public MainBuildingModel(MainBuildingData data, PlotModel plotModel)
		{
		}
	}
}
