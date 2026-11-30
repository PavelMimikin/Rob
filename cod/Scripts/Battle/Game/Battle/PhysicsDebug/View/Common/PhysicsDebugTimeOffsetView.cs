using UnityEngine;

namespace Game.Battle.PhysicsDebug.View.Common
{
	public class PhysicsDebugTimeOffsetView : MonoBehaviour
	{
		public float TimeOffsetNormalized;

		public float TimeOffsetTargetNormalized;

		[Space]
		public long DrawTs;

		public long TargetDrawTs;

		[Space]
		public long SimulatedDrawTs;

		public long PlayerDrawTs;
	}
}
