using System.Numerics;
using Game.Battle.Prediction.References;

namespace Game.Battle.Prediction.Models
{
	public class EntityDeadReckoningModel
	{
		public DeadReckoningStateType StateType;

		public Vector3 CenterOfMassPosition;

		public Quaternion CenterOfMassOrientation;

		public Vector3 LinearVelocity;

		public Vector3 AngularVelocity;

		public readonly DeadReckoningDefaultStateModel DefaultState;

		public readonly DeadReckoningErrorStateModel ErrorState;

		public readonly DeadReckoningErrorWithCollisionStateModel ErrorWithCollisionState;
	}
}
