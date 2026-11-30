using UnityEngine;

namespace Game.Battle.PhysicsDebug.View.Common
{
	public class PhysicsDebugDeadReckoningView : MonoBehaviour
	{
		public int StateType;

		[Space]
		public float DefaultStatePositionError;

		public float DefaultStateRotationError;

		public float DefaultStateLinearVelocityError;

		public float DefaultStateAngularVelocityError;

		[Space]
		public long ErrorStateErrorStartTs;

		public long ErrorStateErrorPredictionCoreTickIndex;

		public long ErrorStateErrorTimeLeft;

		[Space]
		public float ErrorWithCollisionStatePositionError;

		public float ErrorWithCollisionStateRotationError;

		public float ErrorWithCollisionStateLinearVelocityError;

		public float ErrorWithCollisionStateAngularVelocityError;
	}
}
