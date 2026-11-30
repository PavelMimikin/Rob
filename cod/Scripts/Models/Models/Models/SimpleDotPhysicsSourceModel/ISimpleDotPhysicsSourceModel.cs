using System.Numerics;

namespace Models.Models.SimpleDotPhysicsSourceModel
{
	public interface ISimpleDotPhysicsSourceModel
	{
		Vector3 SourcePosition { get; set; }

		Vector3 SourceVelocity { get; set; }

		long SourceTs { get; set; }
	}
}
