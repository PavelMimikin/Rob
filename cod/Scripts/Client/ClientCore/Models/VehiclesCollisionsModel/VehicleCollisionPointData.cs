using System.Numerics;
using Models.Physics.PhysicsBodies;

namespace ClientCore.Models.VehiclesCollisionsModel
{
	public struct VehicleCollisionPointData
	{
		public Vector3 WorldPositionOnVehicle;

		public Vector3 LocalPositionOnVehicle;

		public Vector3 WorldNormalOnAnotherBody;

		public PhysicsBodyId AnotherBodyId;

		public byte AnotherBodySurfaceType;

		public bool LowVelocityContact;

		public bool HighVelocityContact;

		public bool ScratchContact;
	}
}
