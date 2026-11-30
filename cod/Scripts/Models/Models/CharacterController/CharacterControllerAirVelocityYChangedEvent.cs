using Models.Physics.PhysicsBodies;

namespace Models.CharacterController
{
	public struct CharacterControllerAirVelocityYChangedEvent
	{
		public PhysicsBodyId BodyId;

		public float OldAirVelocityY;

		public float NewAirVelocityY;

		public bool WaterSoftCollisionCorrection;
	}
}
