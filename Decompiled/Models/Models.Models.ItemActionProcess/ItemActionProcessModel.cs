using Framework.Replication.Data.Primitive;
using Models.References.Inventory;

namespace Models.Models.ItemActionProcess;

public class ItemActionProcessModel
{
	private readonly IPrimitiveData<ItemActionTypeDescription> _itemActionType;

	private readonly IPrimitiveData<bool> _castProcess;

	private readonly IPrimitiveData<long> _processEndTs;

	public ItemActionTypeDescription ActionType
	{
		get
		{
			return null;
		}
		set
		{
		}
	}

	public bool IsInCast => false;

	public long CastEndTs => 0L;

	public bool IsInPostCast => false;

	public long PostCastEndTs => 0L;

	public ItemActionProcessModel(IPrimitiveData<ItemActionTypeDescription> itemActionType, IPrimitiveData<bool> castProcess, IPrimitiveData<long> processEndTs)
	{
	}

	public void SetCast(long castEndTs)
	{
	}

	public void ClearCast()
	{
	}

	public void SetPostCast(long postCastEndTs)
	{
	}

	public void ClearPostCast()
	{
	}

	public void ClearActionType()
	{
	}

	public void Clear()
	{
	}
}
