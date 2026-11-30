using Framework.Replication.Data.Primitive;
using Models.References.LootObject;

namespace Models.Models.LootObjectModel
{
	public abstract class LootObjectModel : ILootObjectModel
	{
		private readonly IPrimitiveData<bool> _isTaken;

		public bool IsTaken
		{
			get
			{
				return false;
			}
		}

		public abstract LootObjectItemDescription Item { get; }

		protected LootObjectModel(IPrimitiveData<bool> isTaken)
		{
		}

		public void Take()
		{
		}

		public virtual void Reset()
		{
		}
	}
}
