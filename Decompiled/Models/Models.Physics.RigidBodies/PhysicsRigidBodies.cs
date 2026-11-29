using System.Numerics;
using Models.Physics.Collections.Data;
using Models.Physics.RigidBodies.Data;
using Models.Physics.Types;

namespace Models.Physics.RigidBodies;

public static class PhysicsRigidBodies
{
	public static int Add(PhysicsLinkedListData<RigidBodyData> data, int type, in Vector3 position, in Quaternion orientation, ShapeType shapeType, int shapeId, int spatialStructId)
	{
		return 0;
	}

	public static void Remove(PhysicsLinkedListData<RigidBodyData> data, int id)
	{
	}
}
