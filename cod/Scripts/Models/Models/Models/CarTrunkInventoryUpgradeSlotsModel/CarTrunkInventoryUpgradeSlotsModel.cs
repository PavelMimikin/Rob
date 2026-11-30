using System.Collections;
using System.Collections.Generic;
using Framework.Replication.Data.Primitive;
using Framework.Replication.Data.ReferenceMap;
using Models.Models.PrimitiveModel;

namespace Models.Models.CarTrunkInventoryUpgradeSlotsModel
{
	public class CarTrunkInventoryUpgradeSlotsModel<TCarUpgradeSlotDescription, TCarUpgradeDescription> : ICarTrunkInventoryUpgradeSlotsModel<TCarUpgradeSlotDescription, TCarUpgradeDescription>, IEnumerable<IPrimitiveModel<TCarUpgradeDescription>>, IEnumerable where TCarUpgradeDescription : class
	{
		private readonly Dictionary<TCarUpgradeSlotDescription, IPrimitiveModel<TCarUpgradeDescription>> _slots;

		public IPrimitiveModel<TCarUpgradeDescription> this[TCarUpgradeSlotDescription slotDescription]
		{
			get
			{
				return null;
			}
		}

		public CarTrunkInventoryUpgradeSlotsModel(IReferenceMapData<TCarUpgradeSlotDescription, IPrimitiveData<TCarUpgradeDescription>> data)
		{
		}

		public bool IsEmpty()
		{
			return false;
		}

		public void Set(ICarTrunkInventoryUpgradeSlotsModel<TCarUpgradeSlotDescription, TCarUpgradeDescription> slotsModel)
		{
		}

		public void Swap(ICarTrunkInventoryUpgradeSlotsModel<TCarUpgradeSlotDescription, TCarUpgradeDescription> slotsModel)
		{
		}

		public void Clear()
		{
		}

		public IEnumerator<IPrimitiveModel<TCarUpgradeDescription>> GetEnumerator()
		{
			return null;
		}

		IEnumerator IEnumerable.GetEnumerator()
		{
			return null;
		}
	}
}
