using Game.Battle.EntityModel;
using Models.Models.DefenseBlock;

namespace Game.Battle.Entities.LocationDefenseBlock;

public class LocationDefenseBlockEntityModel : Game.Battle.EntityModel.EntityModel
{
	public DefenseBlockPublicModel ServerModel { get; }

	public LocationDefenseBlockEntityModel(int id, DefenseBlockPublicModel serverModel)
		: base(0)
	{
	}
}
