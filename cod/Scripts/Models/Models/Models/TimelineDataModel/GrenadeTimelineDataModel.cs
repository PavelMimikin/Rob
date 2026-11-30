using Models.Models.GrenadeFlyPhysics;
using Models.Models.GrenadeTransform;
using Models.Models.PrimitiveModel;
using Models.Models.Velocity;
using Models.Timeline.Data.Entity;

namespace Models.Models.TimelineDataModel
{
	public class GrenadeTimelineDataModel : ITimelineDataModel<GrenadeTimelineData>
	{
		private readonly GrenadeTransformModel _transform;

		private readonly VelocityModel _sourceVelocity;

		private readonly IPrimitiveModel<long> _sourceTs;

		private readonly GrenadeFlyPhysicsModel _flyPhysics;

		public GrenadeTimelineDataModel(GrenadeTransformModel transform, VelocityModel sourceVelocity, IPrimitiveModel<long> sourceTs, GrenadeFlyPhysicsModel flyPhysics)
		{
		}

		public GrenadeTimelineData Build()
		{
			return default(GrenadeTimelineData);
		}
	}
}
