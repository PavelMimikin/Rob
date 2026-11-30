using Core.Updater;
using Game.Global.ModalDialog;

namespace Game.Battle.Inventory
{
	public class ItemSplitInputUpdater : IUpdater
	{
		private readonly ItemSplitModel _itemSplitModel;

		private readonly SliderModel _sliderModel;

		private int _oldValue;

		public ItemSplitInputUpdater(ItemSplitModel itemSplitModel, SliderModel sliderModel)
		{
		}

		public void Update()
		{
		}
	}
}
