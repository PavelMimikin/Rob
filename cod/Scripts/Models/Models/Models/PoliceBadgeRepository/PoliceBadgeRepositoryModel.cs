using System.Runtime.CompilerServices;
using Models.Data;
using Models.Models.InventoryModel;

namespace Models.Models.PoliceBadgeRepository
{
	public class PoliceBadgeRepositoryModel
	{
		[CompilerGenerated]
		private readonly IInventoryModel _003CInventoryModel_003Ek__BackingField;

		public IInventoryModel InventoryModel
		{
			[CompilerGenerated]
			get
			{
				return _003CInventoryModel_003Ek__BackingField;
			}
		}

		public PoliceBadgeRepositoryModel(PoliceBadgeRepositoryData data)
		{
		}
	}
}
