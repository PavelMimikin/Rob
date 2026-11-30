using Core.Updater;
using Game.Battle.EntityModel.Player;
using Game.Battle.Inventory;
using Game.Global.PlayerPrefsFile;

namespace Game.Battle.Laptop.ShopBuy
{
	public class LaptopNewAvailableItemsModelUpdater : IUpdater
	{
		private readonly PlayerPrefsModel _playerPrefsModel;

		private readonly NewAvailableItemsModel _newAvailableItemsModel;

		public LaptopNewAvailableItemsModelUpdater(PlayerPrefsModel playerPrefsModel, PlayerEntityModel playerEntityModel)
		{
		}

		public void Update()
		{
		}

		private void RemoveItems()
		{
		}

		private void AddItems()
		{
		}
	}
}
