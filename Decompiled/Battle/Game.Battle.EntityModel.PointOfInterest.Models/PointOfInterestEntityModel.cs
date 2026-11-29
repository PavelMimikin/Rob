using Models.Models.PointOfInterest;

namespace Game.Battle.EntityModel.PointOfInterest.Models;

public class PointOfInterestEntityModel : EntityModel
{
	public PointOfInterestModel ServerModel { get; }

	public PointOfInterestEntityModel(int id, PointOfInterestModel serverModel)
		: base(0)
	{
	}
}
