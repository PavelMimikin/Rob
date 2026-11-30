using Game.Battle.Inputs;
using Game.Shared.Models.Screens;

namespace Game.Battle.Inventory
{
	public class InventoryDialogModel : ScreenModel
	{
		public InputModel TotalMoneyInfoInputModel;

		public CurrentInventoryModel CurrentInventoryModel { get; private set; }

		public bool NeedReopenInventory { get; set; }

		public bool NeedSoundOnClose { get; set; }

		public void Open(CurrentInventoryModel inventoryModel)
		{
		}
	}
}
