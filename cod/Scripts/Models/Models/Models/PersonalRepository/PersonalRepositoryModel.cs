using Models.Data;
using Models.Models.InventoryModel;
using Models.Models.Vip;

namespace Models.Models.PersonalRepository
{
	public class PersonalRepositoryModel
	{
		private readonly DynamicLinesCountInventoryModel _inventoryModel;

		public IInventoryModel InventoryModel
		{
			get
			{
				return null;
			}
		}

		public PersonalRepositoryModel(PersonalRepositoryData data)
		{
		}

		public void RefreshLineCount(long now, VipModel vipModel)
		{
		}
	}
}
