using Game.Battle.EntityModel;
using Models.Models.Grenade;

namespace Game.Battle.Entities.Grenade.Models;

public class GrenadeEntityModel : Game.Battle.EntityModel.EntityModel
{
	public GrenadeModel ServerModel { get; }

	public GrenadeClientModel ClientModel { get; }

	public GrenadeEntityModel(int id, GrenadeModel serverModel)
		: base(0)
	{
	}
}
