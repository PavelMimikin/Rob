using Models.References.Utils;

namespace Models.Models.TickDataModels.Car.Wheel
{
	public class CarWheelFrictionTickDataModel
	{
		public Curve LongFrictionCurve;

		public Curve LatFrictionCurve;

		public float LongFrictionStiffness;

		public float LatFrictionStiffness;

		public float BlockFrictionStiffness;

		public float LinearVelocityAlongX;

		public float LinearVelocityAlongZ;

		public float FakeAngularLinearVelocity;

		public bool UseCombinedFrictionType;

		public bool UseBlockedFrictionType;

		public bool UseBurnoutFrictionType;

		public float FrictionForceX;

		public float FrictionForceY;

		public float FrictionForceZ;

		public float FrictionForwardSlipVelocity;

		public float FrictionLateralSlipVelocity;

		public float FrictionMaxLongForce;

		public float FrictionMaxLatForce;

		public float SlipRatio;

		public int SlipRatioSign;

		public float SlipAngle;

		public int SlipAngleSign;

		public float FrictionLongForce;

		public float FrictionLatForce;
	}
}
