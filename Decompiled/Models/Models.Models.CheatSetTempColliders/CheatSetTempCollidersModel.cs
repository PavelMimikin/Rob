using System.Collections.Generic;
using System.Numerics;
using Models.Models.PhysicsScene;
using Models.Physics.PhysicsBodies;
using Models.Replication.Cheats.CollidersListSerializer;

namespace Models.Models.CheatSetTempColliders;

public class CheatSetTempCollidersModel
{
	private readonly List<PhysicsBodyId> _bodyIds;

	private readonly List<BoxColliderSerializerData> _boxes;

	private readonly ICollidersListSerializer _serializer;

	public byte[] SerializeAllTempColliders()
	{
		return null;
	}

	public void DeserializeAndApplyTempColliders(PhysicsSceneModel physicsSceneModel, byte[] data)
	{
	}

	public void AddBoxCollider(PhysicsSceneModel physicsSceneModel, in Vector3 position, in Quaternion orientation, in Vector3 size)
	{
	}

	private void AddBoxBody(PhysicsSceneModel physicsSceneModel, in Vector3 position, in Quaternion orientation, in Vector3 size)
	{
	}

	public void RemoveAllTempColliders(PhysicsSceneModel physicsSceneModel)
	{
	}
}
