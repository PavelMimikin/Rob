using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Models.Data.Settlement.Builder;
using Models.Models.BuilderDoor;
using Models.Models.DamageZone;
using Models.Models.DefenseBlock;
using Models.Models.DescriptionModel;
using Models.Models.DestroyCompoundWall;
using Models.Models.InitializeCompoundWall;
using Models.Models.Plot;
using Models.Models.PlotBuildingKinematicEntities;
using Models.Models.PrimitiveModel;
using Models.Physics.PhysicsBodies;
using Models.References.Builder;
using Models.References.Door;
using Models.Utils.Data.Colliders;

namespace Models.Models.CompoundWallModel
{
	public class CompoundWallModel : ICompoundWallModel
	{
		[CompilerGenerated]
		private readonly DescriptionModel<LocationCompoundWallDescription> _003CDescriptionModel_003Ek__BackingField;

		[CompilerGenerated]
		private readonly InitializeCompoundWallModel _003CInitializeModel_003Ek__BackingField;

		[CompilerGenerated]
		private readonly DestroyCompoundWallModel _003CDestroyModel_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IReadOnlyDictionary<CompoundWallDoorSlotDescription, BuilderDoorModel> _003CDoors_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IReadOnlyList<DamageZoneModel> _003CDamageZones_003Ek__BackingField;

		[CompilerGenerated]
		private readonly List<PhysicsBodyId> _003CBlockingCollidersBodies_003Ek__BackingField;

		[CompilerGenerated]
		private readonly CollidersIdData _003CCollidersIdData_003Ek__BackingField;

		[CompilerGenerated]
		private readonly PlotBuildingKinematicEntitiesModel _003CBuildingKinematicEntitiesModel_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveModel<bool> _003CBlockingColliderFlagModel_003Ek__BackingField;

		[CompilerGenerated]
		private readonly DefenseBlockPublicModel _003CDefenseBlockPublicModel_003Ek__BackingField;

		public DescriptionModel<LocationCompoundWallDescription> DescriptionModel
		{
			[CompilerGenerated]
			get
			{
				return _003CDescriptionModel_003Ek__BackingField;
			}
		}

		public InitializeCompoundWallModel InitializeModel
		{
			[CompilerGenerated]
			get
			{
				return _003CInitializeModel_003Ek__BackingField;
			}
		}

		public DestroyCompoundWallModel DestroyModel
		{
			[CompilerGenerated]
			get
			{
				return _003CDestroyModel_003Ek__BackingField;
			}
		}

		public IReadOnlyDictionary<CompoundWallDoorSlotDescription, BuilderDoorModel> Doors
		{
			[CompilerGenerated]
			get
			{
				return _003CDoors_003Ek__BackingField;
			}
		}

		public IReadOnlyList<DamageZoneModel> DamageZones
		{
			[CompilerGenerated]
			get
			{
				return _003CDamageZones_003Ek__BackingField;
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

		public CompoundWallModel(CompoundWallData data, PlotModel plotModel)
		{
		}
	}
}
