using System.Numerics;

namespace Models.Models.SimpleDotPhysicsSourceModel
{
	public class NoReplicationSimpleDotPhysicsSourceModel : ISimpleDotPhysicsSourceModel
	{
		public Vector3 SourcePosition { get; set; }

		public Vector3 SourceVelocity { get; set; }

		public long SourceTs { get; set; }
	}
}
