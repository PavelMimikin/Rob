namespace Models.Models.PhysicsDebug.Data.Car
{
	public class PhysicsDebugCarWheelTickData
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

		public float LinearVelocityAlongX;

		public float LinearVelocityAlongZ;

		public float FakeAngularLinearVelocity;

		public bool UseCombinedFrictionType;

		public bool UseBlockedFrictionType;

		public bool UseBurnoutFrictionType;

		public float FrictionForwardSlipVelocity;

		public float FrictionLateralSlipVelocity;

		public float FrictionMaxLongForce;

		public float FrictionMaxLatForce;

		public int SlipRatioType;

		public float SlipRatio;

		public int SlipRatioSign;

		public void Clear()
		{
		}

		public void CopyTo(PhysicsDebugCarWheelTickData copy)
		{
		}
	}
}
