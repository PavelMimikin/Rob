using Models.Utils.Extensions.SimpleDotPhysics.Types;

namespace Models.Models.SimpleDotPhysicsStateModel
{
	public class NoReplicationSimpleDotPhysicsStateModel : ISimpleDotPhysicsStateModel
	{
		public SimpleDotPhysicsState State { get; set; }

		public int CollisionsCount { get; set; }
	}
}
