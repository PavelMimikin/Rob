using Framework.Replication.Data.Primitive;

namespace Models.Models.CharacterImmuneState
{
	public class CharacterImmuneStateModel
	{
		private readonly IPrimitiveData<long> _endTs;

		public bool IsActive
		{
			get
			{
				return false;
			}
		}

		public long EndTs
		{
			get
			{
				return 0L;
			}
		}

		public CharacterImmuneStateModel(IPrimitiveData<long> endTs)
		{
		}

		public void Set(long endTs)
		{
		}

		public void Clear()
		{
		}
	}
}
