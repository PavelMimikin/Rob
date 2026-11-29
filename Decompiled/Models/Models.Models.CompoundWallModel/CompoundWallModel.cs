using System.Collections.Generic;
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

namespace Models.Models.CompoundWallModel;

public class CompoundWallModel : ICompoundWallModel
{
	public DescriptionModel<LocationCompoundWallDescription> DescriptionModel { get; }

	public InitializeCompoundWallModel InitializeModel { get; }

	public DestroyCompoundWallModel DestroyModel { get; }

	public IReadOnlyDictionary<CompoundWallDoorSlotDescription, BuilderDoorModel> Doors { get; }

	public IReadOnlyList<DamageZoneModel> DamageZones { get; }

	public List<PhysicsBodyId> BlockingCollidersBodies { get; }

	public CollidersIdData CollidersIdData { get; }

	public PlotBuildingKinematicEntitiesModel BuildingKinematicEntitiesModel { get; }

	public IPrimitiveModel<bool> BlockingColliderFlagModel { get; }

	public DefenseBlockPublicModel DefenseBlockPublicModel { get; }

	public CompoundWallModel(CompoundWallData data, PlotModel plotModel)
	{
	}
}
