using System.Numerics;
using Models.Models.KinematicObject;
using Models.Models.PhysicsScene;
using Models.Utils.Data.Colliders;

namespace Models.Models.KinematicObjectInitialize;

public class KinematicObjectInitializeModel
{
	private readonly KinematicObjectModel _model;

	private readonly CollidersIdData _collidersIdData;

	public KinematicObjectInitializeModel(KinematicObjectModel model, CollidersIdData collidersIdData)
	{
	}

	public void Initialize(PhysicsSceneModel physicsSceneModel, in Vector3 position, in Quaternion orientation)
	{
	}
}
