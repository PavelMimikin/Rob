using System.Numerics;

namespace Models.Physics.NarrowPhase.Utils
{
	public struct NarrowPhaseContactCache
	{
		public Vector3 Position1;

		public Quaternion Orientation1;

		public Vector3 Position2;

		public Quaternion Orientation2;

		public bool HasContact;

		public int FeatureCode;
	}
}
