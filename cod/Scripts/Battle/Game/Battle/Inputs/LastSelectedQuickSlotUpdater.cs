using Core.Updater;
using Models.Models.SelectedQuickSlot;

namespace Game.Battle.Inputs
{
	public class LastSelectedQuickSlotUpdater : IUpdater
	{
		private readonly SelectedQuickSlotModel _selected;

		private readonly QuickSlotsInputModel _quickSlotsInput;

		public LastSelectedQuickSlotUpdater(SelectedQuickSlotModel selected, QuickSlotsInputModel quickSlotsInput)
		{
		}

		public void Update()
		{
		}
	}
}
