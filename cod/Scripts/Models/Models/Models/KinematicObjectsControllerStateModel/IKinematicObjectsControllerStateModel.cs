using Models.References.KinematicObject;

namespace Models.Models.KinematicObjectsControllerStateModel
{
	public interface IKinematicObjectsControllerStateModel
	{
		KinematicObjectMovementStateDescription Value { get; set; }

		long TransitionEndTs { get; set; }
	}
}
