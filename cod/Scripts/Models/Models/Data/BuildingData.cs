using System.Runtime.CompilerServices;
using Framework.Replication.Data;
using Framework.Replication.Data.Primitive;
using Framework.Replication.Data.ReferenceMap;
using Models.References;
using Models.References.Access;
using Models.References.Building;
using Models.References.Camera;
using Models.References.Cargo;
using Models.References.CumulativeObjects;
using Models.References.Location.LocationTraders;
using Models.References.LootNode;
using Models.References.LootObject;

namespace Models.Data
{
	public class BuildingData : CompositeData
	{
		[CompilerGenerated]
		private readonly LocationBuildingDescription _003CDescription_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveData<long> _003CResetTs_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveData<int> _003CResetEmptyAttempts_003Ek__BackingField;

		[CompilerGenerated]
		private readonly ReferenceMapData<LocationCopEquipBoxDescription, IPrimitiveData<bool>> _003CCopEquipBoxes_003Ek__BackingField;

		[CompilerGenerated]
		private readonly ReferenceMapData<RandomLootObjectDescription, RandomLootObjectData> _003CRandomLootObjects_003Ek__BackingField;

		[CompilerGenerated]
		private readonly ReferenceMapData<StaticLootObjectDescription, IPrimitiveData<bool>> _003CStaticLootObjects_003Ek__BackingField;

		[CompilerGenerated]
		private readonly ReferenceMapData<LocationCameraDescription, CameraData> _003CCameras_003Ek__BackingField;

		[CompilerGenerated]
		private readonly ReferenceMapData<LocationNpcDescription, VigilantNpcData> _003CVigilantNpcs_003Ek__BackingField;

		[CompilerGenerated]
		private readonly ReferenceMapData<LocationLootNodeDescription, LootNodeData> _003CLootNodes_003Ek__BackingField;

		[CompilerGenerated]
		private readonly ReferenceMapData<LocationCumulativeChargerDescription, CumulativeChargerData> _003CCumulativeChargers_003Ek__BackingField;

		[CompilerGenerated]
		private readonly ReferenceMapData<LocationStaticCargoDescription, IPrimitiveData<bool>> _003CStaticCargos_003Ek__BackingField;

		[CompilerGenerated]
		private readonly ReferenceMapData<LocationRandomCargoDescription, RandomCargoData> _003CRandomCargos_003Ek__BackingField;

		[CompilerGenerated]
		private readonly ReferenceMapData<LocationAccessEntityDescription, AccessEntityData> _003CAccessEntities_003Ek__BackingField;

		[CompilerGenerated]
		private readonly SafeDoorData _003CSafeDoor_003Ek__BackingField;

		[CompilerGenerated]
		private readonly SafeClosePanelData _003CSafeClosePanel_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveData<long> _003CAlarmTs_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveData<bool> _003CIsAlarm_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveData<bool> _003CIsHackedSecurityPanel_003Ek__BackingField;

		public LocationBuildingDescription Description
		{
			[CompilerGenerated]
			get
			{
				return _003CDescription_003Ek__BackingField;
			}
		}

		public IPrimitiveData<long> ResetTs
		{
			[CompilerGenerated]
			get
			{
				return _003CResetTs_003Ek__BackingField;
			}
		}

		public IPrimitiveData<int> ResetEmptyAttempts
		{
			[CompilerGenerated]
			get
			{
				return _003CResetEmptyAttempts_003Ek__BackingField;
			}
		}

		public ReferenceMapData<LocationCopEquipBoxDescription, IPrimitiveData<bool>> CopEquipBoxes
		{
			[CompilerGenerated]
			get
			{
				return _003CCopEquipBoxes_003Ek__BackingField;
			}
		}

		public ReferenceMapData<RandomLootObjectDescription, RandomLootObjectData> RandomLootObjects
		{
			[CompilerGenerated]
			get
			{
				return _003CRandomLootObjects_003Ek__BackingField;
			}
		}

		public ReferenceMapData<StaticLootObjectDescription, IPrimitiveData<bool>> StaticLootObjects
		{
			[CompilerGenerated]
			get
			{
				return _003CStaticLootObjects_003Ek__BackingField;
			}
		}

		public ReferenceMapData<LocationCameraDescription, CameraData> Cameras
		{
			[CompilerGenerated]
			get
			{
				return _003CCameras_003Ek__BackingField;
			}
		}

		public ReferenceMapData<LocationNpcDescription, VigilantNpcData> VigilantNpcs
		{
			[CompilerGenerated]
			get
			{
				return _003CVigilantNpcs_003Ek__BackingField;
			}
		}

		public ReferenceMapData<LocationLootNodeDescription, LootNodeData> LootNodes
		{
			[CompilerGenerated]
			get
			{
				return _003CLootNodes_003Ek__BackingField;
			}
		}

		public ReferenceMapData<LocationCumulativeChargerDescription, CumulativeChargerData> CumulativeChargers
		{
			[CompilerGenerated]
			get
			{
				return _003CCumulativeChargers_003Ek__BackingField;
			}
		}

		public ReferenceMapData<LocationStaticCargoDescription, IPrimitiveData<bool>> StaticCargos
		{
			[CompilerGenerated]
			get
			{
				return _003CStaticCargos_003Ek__BackingField;
			}
		}

		public ReferenceMapData<LocationRandomCargoDescription, RandomCargoData> RandomCargos
		{
			[CompilerGenerated]
			get
			{
				return _003CRandomCargos_003Ek__BackingField;
			}
		}

		public ReferenceMapData<LocationAccessEntityDescription, AccessEntityData> AccessEntities
		{
			[CompilerGenerated]
			get
			{
				return _003CAccessEntities_003Ek__BackingField;
			}
		}

		public SafeDoorData SafeDoor
		{
			[CompilerGenerated]
			get
			{
				return _003CSafeDoor_003Ek__BackingField;
			}
		}

		public SafeClosePanelData SafeClosePanel
		{
			[CompilerGenerated]
			get
			{
				return _003CSafeClosePanel_003Ek__BackingField;
			}
		}

		public IPrimitiveData<long> AlarmTs
		{
			[CompilerGenerated]
			get
			{
				return _003CAlarmTs_003Ek__BackingField;
			}
		}

		public IPrimitiveData<bool> IsAlarm
		{
			[CompilerGenerated]
			get
			{
				return _003CIsAlarm_003Ek__BackingField;
			}
		}

		public IPrimitiveData<bool> IsHackedSecurityPanel
		{
			[CompilerGenerated]
			get
			{
				return _003CIsHackedSecurityPanel_003Ek__BackingField;
			}
		}

		public BuildingData(LocationBuildingDescription description)
		{
		}
	}
}
