using System.Collections.Generic;
using Framework.Core.Collections;
using Framework.Replication.Data.Dictionary;
using Framework.Replication.Data.Primitive;
using Framework.Replication.Data.ReferenceMap;
using Models.Data;
using Models.Models.BreakableColliderBreakEvents;
using Models.Models.BreakableColliderHits;
using Models.Models.CooldownModel;
using Models.Models.DescriptionModel;
using Models.Models.DoorBreakableCollider;
using Models.Models.DoorBreakableColliderPositions;
using Models.Models.DoorDestroy;
using Models.Models.DoorInitialize;
using Models.Models.DoorPhysics;
using Models.Models.DoorPhysicsBodies;
using Models.Models.DoorState;
using Models.Models.EventModel;
using Models.Models.Events;
using Models.Models.InteractPosition;
using Models.Models.OpenCloseRequest;
using Models.Models.ShotEvents;
using Models.Physics.PhysicsBodies;
using Models.References.Door;

namespace Models.Models.Door;

public class DoorModel
{
	public int Id => 0;

	public DescriptionModel<LocationDoorBaseDescription> DescriptionModel { get; }

	public DoorInitializeModel Initialize { get; }

	public DoorDestroyModel Destroy { get; }

	public DoorPhysicsBodiesModel Bodies { get; }

	public DoorStateModel State { get; }

	public InteractPositionModel Position { get; }

	public DoorPhysicsModel DoorPhysicsModel { get; }

	public OpenCloseRequestModel OpenCloseRequestModel { get; }

	public IEventModel StateChanged { get; }

	public DoorStateChangeCooldownModel StateChangeCooldown { get; }

	public ShotEventsModel ShotEvents { get; }

	public BreakableColliderBreakEventsModel BreakEvents { get; }

	public ReadOnly.List<DoorBreakableColliderModel> BreakableColliderModels { get; }

	public BreakableColliderHitsModel<DoorBreakableColliderDescription> BreakableColliderHits { get; }

	public HashSet<PhysicsBodyId> InteractIgnoreRigidBodies { get; }

	public DoorBreakableColliderPositionsModel BreakableColliderPositionsModel { get; }

	public EventsModel Events { get; }

	public DoorModel(IPrimitiveData<DoorStateDescription> state, IPrimitiveData<long> lastStateChangeTs, ReferenceMapData<DoorBreakableColliderDescription, IPrimitiveData<bool>> breakableCollidersBroken, DictionaryData<int, BreakableColliderHitData> breakableCollidersHits)
	{
	}
}
