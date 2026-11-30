using System.Runtime.CompilerServices;
using Models.Data;
using Models.Models.InventoryModel;
using Models.Models.InventoryRevealId;

namespace Models.Models.CopRewardBox
{
	public class CopRewardBoxModel
	{
		[CompilerGenerated]
		private readonly IInventoryModel _003CInventoryModel_003Ek__BackingField;

		[CompilerGenerated]
		private readonly InventoryRevealIdModel _003CInventoryRevealIdModel_003Ek__BackingField;

		public IInventoryModel InventoryModel
		{
			[CompilerGenerated]
			get
			{
				return _003CInventoryModel_003Ek__BackingField;
			}
		}

		public InventoryRevealIdModel InventoryRevealIdModel
		{
			[CompilerGenerated]
			get
			{
				return _003CInventoryRevealIdModel_003Ek__BackingField;
			}
		}

		public CopRewardBoxModel(CopRewardBoxInventoryData data)
		{
		}
	}
}
