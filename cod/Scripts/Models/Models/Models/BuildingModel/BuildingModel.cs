using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Models.Data;
using Models.Models.AccessEntity;
using Models.Models.BuildingDestroy;
using Models.Models.BuildingGroupLoots;
using Models.Models.BuildingInitialize;
using Models.Models.BuildingRandomCargos;
using Models.Models.BuildingResetTime;
using Models.Models.BuildingStaticCargos;
using Models.Models.Cameras;
using Models.Models.CopEquipBoxes;
using Models.Models.CumulativeChargers;
using Models.Models.LootNodes;
using Models.Models.LootObjectModel.Random;
using Models.Models.LootObjectModel.Static;
using Models.Models.SafeClosePanel;
using Models.Models.SafeDoor;
using Models.Models.SecurityAlarm;
using Models.Models.SecurityPanel;
using Models.Models.VigilantNpcs;
using Models.Physics.PhysicsBodies;
using Models.References.Building;
using Models.Utils.Data.Colliders;
using Models.Utils.Pool;

namespace Models.Models.BuildingModel
{
	public class BuildingModel : IBuildingModel
	{
		private readonly List<PhysicsBodyId> _cameraBodies;

		private readonly List<PhysicsBodyId> _vigilantNpcsBodies;

		private readonly List<PhysicsBodyId> _triggerZoneBodies;

		private readonly List<CollidersIdData> _staticLootCollidersIdData;

		private readonly List<CollidersIdData> _randomLootCollidersIdData;

		private static readonly Pool<CollidersIdData> _collidersIdDataPool;

		[CompilerGenerated]
		private readonly int _003CId_003Ek__BackingField;

		[CompilerGenerated]
		private readonly LocationBuildingDescription _003CDescription_003Ek__BackingField;

		[CompilerGenerated]
		private readonly BuildingResetTimeModel _003CResetTime_003Ek__BackingField;

		[CompilerGenerated]
		private readonly CopEquipBoxesModel _003CCopEquipBoxes_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IEnumerable<StaticLootObjectModel> _003CStaticLootObjects_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IEnumerable<RandomLootObjectModel> _003CRandomLootObjects_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IEnumerable<AccessEntityModel> _003CAccessEntities_003Ek__BackingField;

		[CompilerGenerated]
		private readonly CamerasModel _003CCamerasModel_003Ek__BackingField;

		[CompilerGenerated]
		private readonly BuildingInitializeModel _003CInitializeModel_003Ek__BackingField;

		[CompilerGenerated]
		private readonly BuildingDestroyModel _003CDestroyModel_003Ek__BackingField;

		[CompilerGenerated]
		private readonly VigilantNpcsModel _003CVigilantNpcsModel_003Ek__BackingField;

		[CompilerGenerated]
		private readonly LootNodesModel _003CLootNodesModel_003Ek__BackingField;

		[CompilerGenerated]
		private readonly SecurityPanelModel _003CSecurityPanelModel_003Ek__BackingField;

		[CompilerGenerated]
		private readonly BuildingGroupLootsModel _003CGroupLootsModel_003Ek__BackingField;

		[CompilerGenerated]
		private readonly BuildingStaticCargosModel _003CStaticCargosModel_003Ek__BackingField;

		[CompilerGenerated]
		private readonly BuildingRandomCargosModel _003CRandomCargosModel_003Ek__BackingField;

		[CompilerGenerated]
		private readonly SafeDoorModel _003CSafeDoorModel_003Ek__BackingField;

		[CompilerGenerated]
		private readonly SafeClosePanelModel _003CSafeClosePanelModel_003Ek__BackingField;

		[CompilerGenerated]
		private readonly SecurityAlarmModel _003CSecurityAlarmModel_003Ek__BackingField;

		[CompilerGenerated]
		private readonly CumulativeChargersModel _003CCumulativeChargersModel_003Ek__BackingField;

		public int Id
		{
			[CompilerGenerated]
			get
			{
				return _003CId_003Ek__BackingField;
			}
		}

		public LocationBuildingDescription Description
		{
			[CompilerGenerated]
			get
			{
				return _003CDescription_003Ek__BackingField;
			}
		}

		public BuildingResetTimeModel ResetTime
		{
			[CompilerGenerated]
			get
			{
				return _003CResetTime_003Ek__BackingField;
			}
		}

		public CopEquipBoxesModel CopEquipBoxes
		{
			[CompilerGenerated]
			get
			{
				return _003CCopEquipBoxes_003Ek__BackingField;
			}
		}

		public IEnumerable<StaticLootObjectModel> StaticLootObjects
		{
			[CompilerGenerated]
			get
			{
				return _003CStaticLootObjects_003Ek__BackingField;
			}
		}

		public IEnumerable<RandomLootObjectModel> RandomLootObjects
		{
			[CompilerGenerated]
			get
			{
				return _003CRandomLootObjects_003Ek__BackingField;
			}
		}

		public IEnumerable<AccessEntityModel> AccessEntities
		{
			[CompilerGenerated]
			get
			{
				return _003CAccessEntities_003Ek__BackingField;
			}
		}

		public CamerasModel CamerasModel
		{
			[CompilerGenerated]
			get
			{
				return _003CCamerasModel_003Ek__BackingField;
			}
		}

		public BuildingInitializeModel InitializeModel
		{
			[CompilerGenerated]
			get
			{
				return _003CInitializeModel_003Ek__BackingField;
			}
		}

		public BuildingDestroyModel DestroyModel
		{
			[CompilerGenerated]
			get
			{
				return _003CDestroyModel_003Ek__BackingField;
			}
		}

		public VigilantNpcsModel VigilantNpcsModel
		{
			[CompilerGenerated]
			get
			{
				return _003CVigilantNpcsModel_003Ek__BackingField;
			}
		}

		public LootNodesModel LootNodesModel
		{
			[CompilerGenerated]
			get
			{
				return _003CLootNodesModel_003Ek__BackingField;
			}
		}

		public SecurityPanelModel SecurityPanelModel
		{
			[CompilerGenerated]
			get
			{
				return _003CSecurityPanelModel_003Ek__BackingField;
			}
		}

		public BuildingGroupLootsModel GroupLootsModel
		{
			[CompilerGenerated]
			get
			{
				return _003CGroupLootsModel_003Ek__BackingField;
			}
		}

		public BuildingStaticCargosModel StaticCargosModel
		{
			[CompilerGenerated]
			get
			{
				return _003CStaticCargosModel_003Ek__BackingField;
			}
		}

		public BuildingRandomCargosModel RandomCargosModel
		{
			[CompilerGenerated]
			get
			{
				return _003CRandomCargosModel_003Ek__BackingField;
			}
		}

		public SafeDoorModel SafeDoorModel
		{
			[CompilerGenerated]
			get
			{
				return _003CSafeDoorModel_003Ek__BackingField;
			}
		}

		public SafeClosePanelModel SafeClosePanelModel
		{
			[CompilerGenerated]
			get
			{
				return _003CSafeClosePanelModel_003Ek__BackingField;
			}
		}

		public SecurityAlarmModel SecurityAlarmModel
		{
			[CompilerGenerated]
			get
			{
				return _003CSecurityAlarmModel_003Ek__BackingField;
			}
		}

		public CumulativeChargersModel CumulativeChargersModel
		{
			[CompilerGenerated]
			get
			{
				return _003CCumulativeChargersModel_003Ek__BackingField;
			}
		}

		public BuildingModel(int id, BuildingData data)
		{
		}
	}
}
