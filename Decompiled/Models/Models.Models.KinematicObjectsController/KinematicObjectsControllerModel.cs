using System.Collections.Generic;
using Framework.Core.Unit;
using Models.Data;
using Models.Models.DamageZone;
using Models.Models.InteractEntity;
using Models.Models.KinematicObject;
using Models.Models.KinematicObjectsControllerDestroy;
using Models.Models.KinematicObjectsControllerInitialize;
using Models.Models.KinematicObjectsControllerStateChangeCooldownModel;
using Models.Models.KinematicObjectsControllerStateChangeRequest;
using Models.Models.KinematicObjectsControllerStateModel;
using Models.Models.PositionModel;
using Models.Models.Request;
using Models.Models.TimelineDataModel;
using Models.Physics.PhysicsBodies;
using Models.References.KinematicObject;
using Models.Timeline.Data.Entity;
using Models.Timeline.Data.Internal;

namespace Models.Models.KinematicObjectsController;

public class KinematicObjectsControllerModel
{
	public int Id { get; }

	public int Index { get; }

	public KinematicObjectsControllerDescription Description { get; }

	public IReadOnlyList<KinematicObjectModel> KinematicObjects { get; }

	public HashSet<PhysicsBodyId> InteractIgnoreBodies { get; }

	public IReadOnlyDictionary<PhysicsBodyId, KinematicObjectModel> BodyIdToKinematicObject { get; }

	public IReadOnlyDictionary<int, DamageZoneModel> KinematicObjectIndexToDamageZone { get; }

	public KinematicObjectsControllerInitializeModel Initialize { get; }

	public KinematicObjectsControllerDestroyModel Destroy { get; }

	public IPositionModel Position => null;

	public KinematicObjectsControllerStateChangeRequestModel StateChangeRequest { get; }

	public IKinematicObjectsControllerStateChangeCooldownModel StateChangeCooldown { get; }

	public RequestModel<Unit> StateChangeByObstacleRequest { get; }

	public IKinematicObjectsControllerStateModel State { get; }

	public ITimelineDataModel<KinematicObjectsControllerTimelineData> TimelineData { get; }

	public TimelineSnapshotsData<KinematicObjectsControllerTimelineData> Snapshots { get; }

	public TimelineExtrapolationsData<KinematicObjectsControllerTimelineData> Extrapolation { get; }

	public IInteractEntityModel VehicleInteractEntityModel { get; internal set; }

	public IInteractEntityModel CharacterInteractEntityModel { get; internal set; }

	public KinematicObjectsControllerModel(int id, int index, KinematicObjectsControllerDescription description, KinematicObjectsControllerData data, bool buildTimelineModels, HashSet<PhysicsBodyId> interactIgnoreBodies)
	{
	}
}
