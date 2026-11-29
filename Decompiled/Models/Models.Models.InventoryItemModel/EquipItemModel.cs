using Framework.Replication.Data.Primitive;
using Models.References.Inventory;

namespace Models.Models.InventoryItemModel;

public class EquipItemModel : IInventoryItemModel
{
	private readonly IPrimitiveData<InventoryItemDescription> _data;

	public InventoryItemDescription Value
	{
		get
		{
			return null;
		}
		set
		{
		}
	}

	public bool IsEmpty => false;

	public EquipItemModel(IPrimitiveData<InventoryItemDescription> data)
	{
	}
}
