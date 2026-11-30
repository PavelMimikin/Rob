using System.Numerics;

namespace Game.Battle.Prediction.Models
{
	public class DeadReckoningErrorStateModel
	{
		public long ErrorStartTs;

		public Vector3 ErrorStartCenterOfMassPosition;

		public Quaternion ErrorStartCenterOfMassOrientation;

		public Vector3 ErrorStartLinearVelocity;

		public Vector3 ErrorStartAngularVelocity;

		public long ErrorPredictionCoreTickIndex;

		public Vector3 ErrorFirstPredictionCenterOfMassPosition;

		public Quaternion ErrorFirstPredictionCenterOfMassOrientation;

		public Vector3 ErrorFirstPredictionLinearVelocity;

		public Vector3 ErrorFirstPredictionAngularVelocity;
	}
}
