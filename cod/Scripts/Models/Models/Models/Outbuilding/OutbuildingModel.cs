using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Models.Data.Settlement.Builder;
using Models.Models.BuilderDoor;
using Models.Models.CargoChargeWorkbenches;
using Models.Models.CargoExchangeWorkbench;
using Models.Models.CargoOpenWorkbench;
using Models.Models.CargoProductionWorkbench;
using Models.Models.CargoWorkbenches;
using Models.Models.CollectionTableModel;
using Models.Models.CryptoWorkbenchModel;
using Models.Models.DefenseBlock;
using Models.Models.DescriptionModel;
using Models.Models.DestroyOutbuilding;
using Models.Models.FirstAidCabinet;
using Models.Models.InitializeOutbuilding;
using Models.Models.Plot;
using Models.Models.PlotBuildingKinematicEntities;
using Models.Models.PlotCarGarage;
using Models.Models.PlotHelicopterGarage;
using Models.Models.PrimitiveModel;
using Models.Models.Shelving;
using Models.Models.StorageBox;
using Models.Models.WaterZone;
using Models.Physics.PhysicsBodies;
using Models.References.Builder;
using Models.References.CargoProductionWorkbench;
using Models.References.Collection;
using Models.References.CryptoFarm;
using Models.References.Door;
using Models.References.FirstAidCabinet;
using Models.References.Shelving;
using Models.References.Storage;
using Models.References.Water.Plot;
using Models.Utils.Data.Colliders;

namespace Models.Models.Outbuilding
{
	public class OutbuildingModel
	{
		[CompilerGenerated]
		private readonly DescriptionModel<LocationOutbuildingDescription> _003CDescriptionModel_003Ek__BackingField;

		[CompilerGenerated]
		private readonly InitializeOutbuildingModel _003CInitializeModel_003Ek__BackingField;

		[CompilerGenerated]
		private readonly DestroyOutbuildingModel _003CDestroyModel_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveModel<CollectionTableDescription> _003CCollectionTableSlot_003Ek__BackingField;

		[CompilerGenerated]
		private readonly ICollectionTableModel _003CCollectionTableModel_003Ek__BackingField;

		[CompilerGenerated]
		private readonly PlotCarGarageModel _003CCarGarage_003Ek__BackingField;

		[CompilerGenerated]
		private readonly PlotHelicopterGarageModel _003CHelicopterGarage_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IReadOnlyDictionary<StorageSlotDescription, IPrimitiveModel<StorageDescription>> _003CStorageSlots_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IReadOnlyDictionary<StorageSlotDescription, StorageBoxModel> _003CStorages_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IReadOnlyDictionary<ShelvingSlotDescription, IPrimitiveModel<ShelvingDescription>> _003CShelvingSlots_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IReadOnlyDictionary<ShelvingSlotDescription, ShelvingModel> _003CShelvings_003Ek__BackingField;

		[CompilerGenerated]
		private readonly List<PhysicsBodyId> _003CBlockingCollidersBodies_003Ek__BackingField;

		[CompilerGenerated]
		private readonly CollidersIdData _003CCollidersIdData_003Ek__BackingField;

		[CompilerGenerated]
		private readonly PlotBuildingKinematicEntitiesModel _003CBuildingKinematicEntitiesModel_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IReadOnlyDictionary<OutbuildingDoorSlotDescription, BuilderDoorModel> _003CDoors_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IReadOnlyDictionary<OutbuildingPlotWaterZoneSlotDescription, WaterZoneModel> _003CWaterZones_003Ek__BackingField;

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
		private readonly Dictionary<PlotBuildingCryptoWorkbenchSlotDescription, CryptoWorkbenchPublicModel> _003CCryptoWorkbenchModels_003Ek__BackingField;

		[CompilerGenerated]
		private readonly Dictionary<CargoProductionWorkbenchSlotDescription, CargoProductionWorkbenchModel> _003CCargoProductionWorkbenchModels_003Ek__BackingField;

		[CompilerGenerated]
		private readonly CargoChargeWorkbenchesModel _003CCargoChargeWorkbenchesModel_003Ek__BackingField;

		public DescriptionModel<LocationOutbuildingDescription> DescriptionModel
		{
			[CompilerGenerated]
			get
			{
				return _003CDescriptionModel_003Ek__BackingField;
			}
		}

		public InitializeOutbuildingModel InitializeModel
		{
			[CompilerGenerated]
			get
			{
				return _003CInitializeModel_003Ek__BackingField;
			}
		}

		public DestroyOutbuildingModel DestroyModel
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

		public PlotCarGarageModel CarGarage
		{
			[CompilerGenerated]
			get
			{
				return _003CCarGarage_003Ek__BackingField;
			}
		}

		public PlotHelicopterGarageModel HelicopterGarage
		{
			[CompilerGenerated]
			get
			{
				return _003CHelicopterGarage_003Ek__BackingField;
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

		public IReadOnlyDictionary<OutbuildingDoorSlotDescription, BuilderDoorModel> Doors
		{
			[CompilerGenerated]
			get
			{
				return _003CDoors_003Ek__BackingField;
			}
		}

		public IReadOnlyDictionary<OutbuildingPlotWaterZoneSlotDescription, WaterZoneModel> WaterZones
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

		public Dictionary<PlotBuildingCryptoWorkbenchSlotDescription, CryptoWorkbenchPublicModel> CryptoWorkbenchModels
		{
			[CompilerGenerated]
			get
			{
				return _003CCryptoWorkbenchModels_003Ek__BackingField;
			}
		}

		public Dictionary<CargoProductionWorkbenchSlotDescription, CargoProductionWorkbenchModel> CargoProductionWorkbenchModels
		{
			[CompilerGenerated]
			get
			{
				return _003CCargoProductionWorkbenchModels_003Ek__BackingField;
			}
		}

		public CargoChargeWorkbenchesModel CargoChargeWorkbenchesModel
		{
			[CompilerGenerated]
			get
			{
				return _003CCargoChargeWorkbenchesModel_003Ek__BackingField;
			}
		}

		public OutbuildingModel(OutbuildingData data, OutbuildingSlotDescription outbuildingSlotDescription, PlotModel plotModel)
		{
		}
	}
}
