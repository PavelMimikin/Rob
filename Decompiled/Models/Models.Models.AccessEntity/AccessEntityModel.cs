using Models.Data;
using Models.Models.PositionModel;
using Models.References.Access;

namespace Models.Models.AccessEntity;

public class AccessEntityModel
{
	public int Id { get; }

	public LocationAccessEntityDescription Description { get; }

	public IPositionModel InteractPositionModel { get; }

	public IPositionModel PositionModel { get; }

	public AccessStateModel AccessStateModel { get; }

	public AccessEntityModel(AccessEntityData data)
	{
	}
}
