using Models.Data;
using Models.Models.GrenadeDestroy;
using Models.Models.GrenadeFlyPhysics;
using Models.Models.GrenadeInitialize;
using Models.Models.GrenadeOwner;
using Models.Models.GrenadeTransform;
using Models.Models.GrenadeTrigger;
using Models.Models.PrimitiveModel;
using Models.Models.TimelineDataModel;
using Models.Models.Velocity;
using Models.References.Grenade;
using Models.Timeline.Data.Entity;
using Models.Timeline.Data.Internal;

namespace Models.Models.Grenade;

public class GrenadeModel
{
	public int Id { get; }

	public GrenadeDescription Description { get; }

	public GrenadeInitializeModel Initialize { get; }

	public GrenadeDestroyModel Destroy { get; }

	public GrenadeTransformModel Transform { get; }

	public VelocityModel SourceVelocity { get; }

	public IPrimitiveModel<long> SourceTs { get; }

	public GrenadeFlyPhysicsModel FlyPhysics { get; }

	public IPrimitiveModel<long> TriggerTimerEndTs { get; }

	public GrenadeTriggerModel Trigger { get; }

	public IPrimitiveModel<int> PeriodsCounter { get; }

	public IPrimitiveModel<long> RemoveTs { get; }

	public GrenadeOwnerModel Owner { get; }

	public ITimelineDataModel<GrenadeTimelineData> TimelineData { get; }

	public TimelineSnapshotsData<GrenadeTimelineData> Snapshots { get; }

	public TimelineExtrapolationsData<GrenadeTimelineData> Extrapolation { get; }

	public GrenadeModel(int id, GrenadeData data, TimelineSnapshotsData<GrenadeTimelineData> timelineSnapshotsData, TimelineExtrapolationsData<GrenadeTimelineData> timelineExtrapolationsData)
	{
	}
}
