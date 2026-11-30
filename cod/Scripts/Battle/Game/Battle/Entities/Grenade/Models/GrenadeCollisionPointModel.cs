using System.Numerics;

namespace Game.Battle.Entities.Grenade.Models
{
	public class GrenadeCollisionPointModel
	{
		public bool HasLastSourceData;

		public Vector3 LastSourcePosition;

		public Vector3 LastSourceVelocity;

		public long LastSourceTs;

		public bool HasCollision;

		public Vector3 CollisionPoint;

		public bool HasAdditionalCollisionData;

		public Vector3 ContactNormalAdditionalCollisionData;

		public byte ContactSurfaceTypeAdditionalCollisionData;
	}
}
