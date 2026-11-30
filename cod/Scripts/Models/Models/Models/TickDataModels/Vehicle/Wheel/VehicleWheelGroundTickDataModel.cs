using Models.Physics.PhysicsBodies;

namespace Models.Models.TickDataModels.Vehicle.Wheel
{
	public class VehicleWheelGroundTickDataModel
	{
		public float GroundSearchCastLength;

		public float LargeSlopeGroundSurfaceAngleCos;

		public float MaxAngleFromWheelsToGroundSurfaceCos;

		public bool TakeLargeSlopeAsGround;

		public bool GroundFound;

		public bool IsGroundWithLargeSlope;

		public PhysicsBodyId GroundBodyId;

		public float GroundContactPositionX;

		public float GroundContactPositionY;

		public float GroundContactPositionZ;

		public float GroundContactNormalX;

		public float GroundContactNormalY;

		public float GroundContactNormalZ;

		public float GroundContactDistance;

		public byte GroundContactSurfaceType;

		public readonly float[] GroundOrientationMatrix;

		public bool IsTouchGround;
	}
}
