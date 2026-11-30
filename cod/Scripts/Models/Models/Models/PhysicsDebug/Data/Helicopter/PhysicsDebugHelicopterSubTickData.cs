using System.Numerics;

namespace Models.Models.PhysicsDebug.Data.Helicopter
{
	public class PhysicsDebugHelicopterSubTickData
	{
		public Vector3 PositionCoM;

		public Quaternion OrientationCoM;

		public Vector3 LinearVelocity;

		public Vector3 AngularVelocity;

		public void Clear()
		{
		}

		public void CopyTo(PhysicsDebugHelicopterSubTickData copy)
		{
		}
	}
}
