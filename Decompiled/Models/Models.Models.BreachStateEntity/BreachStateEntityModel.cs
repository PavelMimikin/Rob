using Models.Data;

namespace Models.Models.BreachStateEntity;

public class BreachStateEntityModel
{
	private readonly BreachEntityData _data;

	public bool IsActive => false;

	public long EndTs => 0L;

	public BreachStateEntityModel(BreachEntityData data)
	{
	}

	public void Start(long endTs)
	{
	}

	public void Clear()
	{
	}
}
