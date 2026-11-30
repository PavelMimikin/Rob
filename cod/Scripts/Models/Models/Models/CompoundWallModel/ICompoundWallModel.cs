using System.Collections.Generic;
using Models.Models.BuilderDoor;
using Models.Models.DamageZone;
using Models.Models.DefenseBlock;
using Models.Models.DescriptionModel;
using Models.Models.DestroyCompoundWall;
using Models.Models.InitializeCompoundWall;
using Models.Models.PlotBuildingKinematicEntities;
using Models.Models.PrimitiveModel;
using Models.Physics.PhysicsBodies;
using Models.References.Builder;
using Models.References.Door;
using Models.Utils.Data.Colliders;

namespace Models.Models.CompoundWallModel
{
	public interface ICompoundWallModel
	{
		DescriptionModel<LocationCompoundWallDescription> DescriptionModel { get; }

		InitializeCompoundWallModel InitializeModel { get; }

		DestroyCompoundWallModel DestroyModel { get; }

		IReadOnlyDictionary<CompoundWallDoorSlotDescription, BuilderDoorModel> Doors { get; }

		IReadOnlyList<DamageZoneModel> DamageZones { get; }

		List<PhysicsBodyId> BlockingCollidersBodies { get; }

		CollidersIdData CollidersIdData { get; }

		PlotBuildingKinematicEntitiesModel BuildingKinematicEntitiesModel { get; }

		IPrimitiveModel<bool> BlockingColliderFlagModel { get; }

		DefenseBlockPublicModel DefenseBlockPublicModel { get; }
	}
}
