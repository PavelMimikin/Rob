using System.Numerics;
using Models.Physics.PhysicsBodies;

namespace Models.Models.ShotEvents
{
	public struct ShotEventData
	{
		public ShotEventType Type;

		public int ShotOwnerEntityId;

		public PhysicsBodyId ColliderBodyId;

		public Vector3 SourcePosition;

		public Vector3 HitPosition;
	}
}
