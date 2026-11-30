using Models.Models.PocketSlotModel;
using Models.Models.PocketSlotsModel;
using Models.References.Inventory;

namespace Models.Models.PocketsModel
{
	public interface IPocketsModel
	{
		int StartPocketsCount { get; }

		int Count { get; }

		IPocketSlotsModel Slots { get; }

		bool TryGetSlot(PocketSlotDescription slot, out IPocketSlotModel model);
	}
}
