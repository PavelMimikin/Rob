using System.Numerics;

namespace Game.Battle.Entities.Vehicles.Models
{
	public class VehiclePhysicsDataModel
	{
		public Vector3 CenterOfMassPosition;

		public Quaternion CenterOfMassOrientation;

		public Vector3 PivotPosition;

		public Quaternion PivotOrientation;

		public Vector3 LinearVelocity;

		public Vector3 AngularVelocity;
	}
}
