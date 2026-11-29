using Models.References.KinematicObject;

namespace Game.Battle.Entities.KinematicObjectsController.Models;

public class KinematicObjectsControllerClientModel
{
	private const float _minThreshold = 0.01f;

	private const float _maxThreshold = 0.99f;

	public KinematicObjectsControllerNormalizedPositionModel NormalizedPositionModel { get; }

	public KinematicObjectMovementStateDescription KinematicObjectsControllerState { get; set; }

	public bool IsMoving => false;

	public bool HasState => false;

	public KinematicObjectsControllerClientModel(KinematicObjectsControllerNormalizedPositionModel normalizedPositionModel)
	{
	}
}
