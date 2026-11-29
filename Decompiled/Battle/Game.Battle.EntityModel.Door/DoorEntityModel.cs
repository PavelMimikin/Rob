namespace Game.Battle.EntityModel.Door;

public class DoorEntityModel<T> : EntityModel
{
	public T ServerModel { get; }

	public DoorEntityModel(int id, T serverModel)
		: base(0)
	{
	}
}
