using Models.Physics.PhysicsBodies;

namespace Models.HitBox.Data
{
	public struct HitBoxData
	{
		public PhysicsBodyId BodyId;

		public int PartsStartPointer;

		public int PartsCount;

		public float MinX;

		public float MinY;

		public float MinZ;

		public float MaxX;

		public float MaxY;

		public float MaxZ;

		public int PreviousHitBoxId;
	}
}
