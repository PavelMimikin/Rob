using Framework.Replication.Data.Primitive;
using Models.Utils.Extensions.SimpleDotPhysics.Types;

namespace Models.Models.GrenadeFlyPhysics
{
	public class GrenadeFlyPhysicsModel
	{
		private readonly IPrimitiveData<bool> _isSleeping;

		public SimpleDotPhysicsState State { get; set; }

		public int CollisionsCount { get; set; }

		public bool IsSleeping
		{
			get
			{
				return false;
			}
		}

		public GrenadeFlyPhysicsModel(IPrimitiveData<bool> isSleeping)
		{
		}

		public void Sleep()
		{
		}
	}
}
