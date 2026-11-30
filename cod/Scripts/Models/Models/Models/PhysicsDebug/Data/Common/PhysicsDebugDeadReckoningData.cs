namespace Models.Models.PhysicsDebug.Data.Common
{
	public class PhysicsDebugDeadReckoningData
	{
		public int StateType;

		public float DefaultStatePositionError;

		public float DefaultStateRotationError;

		public float DefaultStateLinearVelocityError;

		public float DefaultStateAngularVelocityError;

		public long ErrorStateErrorStartTs;

		public long ErrorStateErrorPredictionCoreTickIndex;

		public long ErrorStateErrorTimeLeft;

		public float ErrorWithCollisionStatePositionError;

		public float ErrorWithCollisionStateRotationError;

		public float ErrorWithCollisionStateLinearVelocityError;

		public float ErrorWithCollisionStateAngularVelocityError;

		public void Clear()
		{
		}

		public void CopyTo(PhysicsDebugDeadReckoningData copy)
		{
		}
	}
}
