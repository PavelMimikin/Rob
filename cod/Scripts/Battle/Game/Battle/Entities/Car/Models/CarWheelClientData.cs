using Models.References.Vehicle;

namespace Game.Battle.Entities.Car.Models
{
	public class CarWheelClientData
	{
		public VehicleWheelDescription Description;

		public float SpringLength;

		public bool IsTouchGround;

		public byte GroundSurfaceType;

		public float SlipRatio;

		public int SlipRatioSign;

		public float SlipAngle;

		public int SlipAngleSign;
	}
}
