using System.Numerics;

namespace Game.Battle.Prediction.Models
{
	public class DeadReckoningDefaultStateModel
	{
		public Vector3 CenterOfMassPositionError;

		public Quaternion CenterOfMassOrientationError;

		public Vector3 LinearVelocityError;

		public Vector3 AngularVelocityError;
	}
}
