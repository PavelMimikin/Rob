using System.Numerics;
using Models.Physics.Utils;

namespace Models.Models.PhysicsDebug.Data.BattleCharacter
{
	public class PhysicsDebugBattleCharacterSubTickData
	{
		public Vector3 PositionCoM;

		public Quaternion OrientationCoM;

		public Vector3 LinearVelocity;

		public int ManifoldsCount;

		public ManifoldPoint[] Manifolds;

		public void Clear()
		{
		}

		public void CopyTo(PhysicsDebugBattleCharacterSubTickData copy)
		{
		}
	}
}
