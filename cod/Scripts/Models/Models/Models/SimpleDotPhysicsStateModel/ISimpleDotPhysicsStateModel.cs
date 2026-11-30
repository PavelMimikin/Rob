using Models.Utils.Extensions.SimpleDotPhysics.Types;

namespace Models.Models.SimpleDotPhysicsStateModel
{
	public interface ISimpleDotPhysicsStateModel
	{
		SimpleDotPhysicsState State { get; set; }

		int CollisionsCount { get; set; }
	}
}
