namespace Game.Battle.EntityModel;

public abstract class EntityModel : IEntityModel
{
	public int Id { get; }

	protected EntityModel(int id)
	{
	}
}
