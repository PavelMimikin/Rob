using System.Numerics;
using Models.Physics.Utils;

namespace Models.Models.PhysicsDebug.Data.Car
{
	public class PhysicsDebugCarSubTickData
	{
		public Vector3 PositionCoM;

		public Quaternion OrientationCoM;

		public Vector3 LinearVelocity;

		public Vector3 AngularVelocity;

		public int ManifoldsCount;

		public ManifoldPoint[] Manifolds;

		public void Clear()
		{
		}

		public void CopyTo(PhysicsDebugCarSubTickData copy)
		{
		}
	}
}
