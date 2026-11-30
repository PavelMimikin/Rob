using System.Collections;
using System.Collections.Generic;
using Models.Models.PrimitiveModel;

namespace Models.Models.CarTrunkInventoryUpgradeSlotsModel
{
	public interface ICarTrunkInventoryUpgradeSlotsModel<TCarUpgradeSlotDescription, TCarUpgradeDescription> : IEnumerable<IPrimitiveModel<TCarUpgradeDescription>>, IEnumerable
	{
		IPrimitiveModel<TCarUpgradeDescription> this[TCarUpgradeSlotDescription slotDescription] { get; }

		bool IsEmpty();

		void Set(ICarTrunkInventoryUpgradeSlotsModel<TCarUpgradeSlotDescription, TCarUpgradeDescription> slotsModel);

		void Swap(ICarTrunkInventoryUpgradeSlotsModel<TCarUpgradeSlotDescription, TCarUpgradeDescription> slotsModel);

		void Clear();
	}
}
