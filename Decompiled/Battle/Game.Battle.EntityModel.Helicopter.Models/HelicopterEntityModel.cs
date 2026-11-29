using Models.Models.Helicopter;

namespace Game.Battle.EntityModel.Helicopter.Models;

public class HelicopterEntityModel : EntityModel
{
	public HelicopterModel ServerModel { get; }

	public HelicopterClientModel ClientModel { get; }

	public HelicopterEntityModel(int id, HelicopterModel serverModel)
		: base(0)
	{
	}
}
