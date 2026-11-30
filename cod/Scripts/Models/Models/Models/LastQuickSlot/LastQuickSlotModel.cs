using Framework.Replication.Data.Primitive;
using Models.References.Inventory;

namespace Models.Models.LastQuickSlot
{
	public class LastQuickSlotModel
	{
		private readonly IPrimitiveData<QuickSlotDescription> _slot;

		private readonly IPrimitiveData<bool> _isEmptyHands;

		public bool IsSet
		{
			get
			{
				return false;
			}
		}

		public bool IsEmptyHands
		{
			get
			{
				return false;
			}
		}

		public QuickSlotDescription Slot
		{
			get
			{
				return null;
			}
		}

		public LastQuickSlotModel(IPrimitiveData<QuickSlotDescription> slot, IPrimitiveData<bool> isEmptyHands)
		{
		}

		public void Set(QuickSlotDescription slot, bool isEmptyHands)
		{
		}

		public void Unset()
		{
		}
	}
}
