namespace Models.Models.PhysicsDebug.Data.Common
{
	public class PhysicsDebugTimeOffsetData
	{
		public float TimeOffsetNormalized;

		public float TimeOffsetTargetNormalized;

		public long DrawTs;

		public long TargetDrawTs;

		public long SimulatedDrawTs;

		public long PlayerDrawTs;

		public void Clear()
		{
		}

		public void CopyTo(PhysicsDebugTimeOffsetData copy)
		{
		}
	}
}
