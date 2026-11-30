using Core.Pool;
using Core.Updater;
using Game.Battle.Entities.Grenade.Models;
using Models.Models.GrenadeFlyPhysics;
using Models.Models.GrenadeTransform;
using Models.Models.GrenadeTrigger;
using Models.Models.PrimitiveModel;
using Models.Models.Velocity;
using Models.References.Grenade;
using Models.Timeline.Data.Entity;
using Models.Timeline.Data.Internal;

namespace Game.Battle.Entities.Grenade.Updaters
{
	public class GrenadeDataInterpolationUpdater : UpdaterPoolItem, IUpdater
	{
		private GrenadeDataInterpolationModel _interpolationModel;

		private GrenadeDescription _grenadeDescription;

		private GrenadeTransformModel _serverTransform;

		private VelocityModel _serverSourceVelocity;

		private IPrimitiveModel<long> _serverSourceTs;

		private GrenadeFlyPhysicsModel _serverFlyPhysics;

		private GrenadeTriggerModel _serverTrigger;

		private TimelineSnapshotsData<GrenadeTimelineData> _snapshots;

		private TimelineExtrapolationsData<GrenadeTimelineData> _extrapolations;

		private GrenadeDrawTsModel _drawTsModel;

		public GrenadeDataInterpolationUpdater Init(GrenadeDataInterpolationModel interpolationModel, GrenadeDescription grenadeDescription, GrenadeTransformModel serverTransform, VelocityModel serverSourceVelocity, IPrimitiveModel<long> serverSourceTs, GrenadeFlyPhysicsModel serverFlyPhysics, GrenadeTriggerModel serverTrigger, TimelineSnapshotsData<GrenadeTimelineData> snapshots, TimelineExtrapolationsData<GrenadeTimelineData> extrapolations, GrenadeDrawTsModel drawTsModel)
		{
			return null;
		}

		protected override void Dispose()
		{
		}

		protected override void OnUpdate()
		{
		}

		void IUpdater.Update()
		{
		}
	}
}
