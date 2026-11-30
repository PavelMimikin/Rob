using UnityEngine;

namespace Game.Battle.PhysicsDebug.View.Car
{
	public class PhysicsDebugCarWheelView : MonoBehaviour
	{
		public Vector3 LinearVelocityAtLink;

		public float LinearVelocityAtLinkAlongLinkDirection;

		[Space]
		public bool GroundFound;

		public float GroundContactDistance;

		[Space]
		public float SpringLengthFromData;

		public float SpringLengthCalculated;

		[Space]
		public float SpringContactDepth;

		public float SpringContactSpeed;

		[Space]
		public float ContactDepth;

		public float ContactSpeed;

		public float Stiffness;

		public float Damper;

		[Space]
		public float LinkVelocityAlongSuspensionDirection;

		[Space]
		public float IdleForce;

		public float StiffnessForce;

		public float DamperForce;

		public float TotalForce;

		[Space]
		public float LinearVelocityAlongX;

		public float LinearVelocityAlongZ;

		[Space]
		public float FakeAngularLinearVelocity;

		[Space]
		public bool UseCombinedFrictionType;

		public bool UseBlockedFrictionType;

		public bool UseBurnoutFrictionType;

		[Space]
		public float FrictionForwardSlipVelocity;

		public float FrictionLateralSlipVelocity;

		[Space]
		public float FrictionMaxLongForce;

		public float FrictionMaxLatForce;

		[Space]
		public int SlipRatioType;

		public float SlipRatio;

		public int SlipRatioSign;
	}
}
