using Framework.Replication.Data.Primitive;

namespace Models.Models.Interact
{
	public class InteractModel
	{
		private const int _empty = -1;

		private readonly IPrimitiveData<int> _entityId;

		public bool Contains
		{
			get
			{
				return false;
			}
		}

		public int EntityId
		{
			get
			{
				return 0;
			}
		}

		public InteractModel(IPrimitiveData<int> entityId)
		{
		}

		public bool CheckInteract(int entityId)
		{
			return false;
		}

		public void Set(int entityId)
		{
		}

		public void Unset()
		{
		}
	}
}
