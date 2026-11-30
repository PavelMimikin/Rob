namespace Models.Models.PhysicsDebug.Data.Helicopter
{
	public class PhysicsDebugHelicopterWheelTickData
	{
		public bool GroundFound;

		public float GroundContactDistance;

		public bool IsGroundWithLargeSlope;

		public float SpringLengthFromData;

		public float SpringLengthCalculated;

		public float SpringContactDepth;

		public float SpringContactSpeed;

		public float ContactDepth;

		public float ContactSpeed;

		public float Stiffness;

		public float Damper;

		public float LinkVelocityAlongSuspensionDirection;

		public float IdleForce;

		public float StiffnessForce;

		public float DamperForce;

		public float TotalForce;

		public void Clear()
		{
		}

		public void CopyTo(PhysicsDebugHelicopterWheelTickData copy)
		{
		}
	}
}
