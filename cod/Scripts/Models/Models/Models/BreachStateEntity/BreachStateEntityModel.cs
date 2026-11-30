using Models.Data;

namespace Models.Models.BreachStateEntity
{
	public class BreachStateEntityModel
	{
		private readonly BreachEntityData _data;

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

		public BreachStateEntityModel(BreachEntityData data)
		{
		}

		public void Start(long endTs)
		{
		}

		public void Clear()
		{
		}
	}
}
