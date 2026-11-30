using Core.Updater;
using Game.Global.ModalDialog;

namespace Game.Battle.ShopSplit
{
	public class TraderSplitInputUpdater : IUpdater
	{
		private readonly ShopSplitModel _splitModel;

		private readonly SliderModel _sliderModel;

		private int _oldValue;

		public TraderSplitInputUpdater(ShopSplitModel splitModel, SliderModel sliderModel)
		{
		}

		public void Update()
		{
		}
	}
}
