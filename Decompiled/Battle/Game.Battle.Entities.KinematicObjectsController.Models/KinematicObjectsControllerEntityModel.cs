using Game.Battle.EntityModel;
using Models.Models.KinematicObjectsController;

namespace Game.Battle.Entities.KinematicObjectsController.Models;

public class KinematicObjectsControllerEntityModel : Game.Battle.EntityModel.EntityModel
{
	public KinematicObjectsControllerModel ServerModel { get; }

	public KinematicObjectsControllerClientModel ClientModel { get; }

	public KinematicObjectsControllerEntityModel(int id, KinematicObjectsControllerModel serverModel, KinematicObjectsControllerNormalizedPositionModel normalizedPositionModel)
		: base(0)
	{
	}
}
