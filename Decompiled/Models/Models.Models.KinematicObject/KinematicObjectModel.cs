using Models.Models.KinematicObjectDestroy;
using Models.Models.KinematicObjectInitialize;
using Models.Models.KinematicObjectTransform;
using Models.Models.KinematicObjectVelocities;
using Models.References.KinematicObject;
using Models.Utils.Data.Colliders;

namespace Models.Models.KinematicObject;

public class KinematicObjectModel
{
	public KinematicObjectDescription Description { get; }

	public CollidersIdData CollidersIdData { get; }

	public KinematicObjectInitializeModel Initialize { get; }

	public KinematicObjectDestroyModel Destroy { get; }

	public KinematicObjectTransformModel Transform { get; }

	public KinematicObjectVelocitiesModel Velocities { get; }

	public KinematicObjectModel(KinematicObjectDescription description)
	{
	}
}
