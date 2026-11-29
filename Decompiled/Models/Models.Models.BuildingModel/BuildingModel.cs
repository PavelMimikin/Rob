using System.Collections.Generic;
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

namespace Models.Models.BuildingModel;

public class BuildingModel : IBuildingModel
{
	private readonly List<PhysicsBodyId> _cameraBodies;

	private readonly List<PhysicsBodyId> _vigilantNpcsBodies;

	private readonly List<PhysicsBodyId> _triggerZoneBodies;

	private readonly List<CollidersIdData> _staticLootCollidersIdData;

	private readonly List<CollidersIdData> _randomLootCollidersIdData;

	private static readonly Pool<CollidersIdData> _collidersIdDataPool;

	public int Id { get; }

	public LocationBuildingDescription Description { get; }

	public BuildingResetTimeModel ResetTime { get; }

	public CopEquipBoxesModel CopEquipBoxes { get; }

	public IEnumerable<StaticLootObjectModel> StaticLootObjects { get; }

	public IEnumerable<RandomLootObjectModel> RandomLootObjects { get; }

	public IEnumerable<AccessEntityModel> AccessEntities { get; }

	public CamerasModel CamerasModel { get; }

	public BuildingInitializeModel InitializeModel { get; }

	public BuildingDestroyModel DestroyModel { get; }

	public VigilantNpcsModel VigilantNpcsModel { get; }

	public LootNodesModel LootNodesModel { get; }

	public SecurityPanelModel SecurityPanelModel { get; }

	public BuildingGroupLootsModel GroupLootsModel { get; }

	public BuildingStaticCargosModel StaticCargosModel { get; }

	public BuildingRandomCargosModel RandomCargosModel { get; }

	public SafeDoorModel SafeDoorModel { get; }

	public SafeClosePanelModel SafeClosePanelModel { get; }

	public SecurityAlarmModel SecurityAlarmModel { get; }

	public CumulativeChargersModel CumulativeChargersModel { get; }

	public BuildingModel(int id, BuildingData data)
	{
	}
}
