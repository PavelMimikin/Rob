using Framework.Replication.Data.Primitive;
using Models.References.Inventory;

namespace Models.Models.LastQuickSlot;

public class LastQuickSlotModel
{
	private readonly IPrimitiveData<QuickSlotDescription> _slot;

	private readonly IPrimitiveData<bool> _isEmptyHands;

	public bool IsSet => false;

	public bool IsEmptyHands => false;

	public QuickSlotDescription Slot => null;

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
