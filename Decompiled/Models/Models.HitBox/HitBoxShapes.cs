using System.Numerics;
using System.Runtime.CompilerServices;
using Models.HitBox.Data;
using Models.HitBox.Data.Shapes;
using Models.Physics.Collections.Data;
using Models.Physics.Shapes.Data.Hull;

namespace Models.HitBox;

public static class HitBoxShapes
{
	public static int AddSphereShape(HitBoxShapesData data, in Vector3 position, float radius)
	{
		return 0;
	}

	public static int AddCapsuleShape(HitBoxShapesData data, in Vector3 position, in Vector3 up, float radius, float length)
	{
		return 0;
	}

	public static int AddBoxShape(HitBoxShapesData data, in Vector3 position, in Quaternion orientation, float width, float height, float length)
	{
		return 0;
	}

	public static int AddHullShape(HitBoxShapesData data, in Vector3 position, in Quaternion orientation, int hullDataId)
	{
		return 0;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static int AddHullData(HitBoxShapesData data, in HullShapeData hullData)
	{
		return 0;
	}

	private static void SetSphereShape(ref HitBoxSphereShape shape, in Vector3 position, float radius)
	{
	}

	private static void SetCapsuleShape(ref HitBoxCapsuleShape shape, in Vector3 position, in Vector3 up, float radius, float length)
	{
	}

	private static void SetBoxShape(ref HitBoxBoxShape shape, in Vector3 position, in Quaternion orientation, float width, float height, float length)
	{
	}

	private static void SetHullShape(ref HitBoxHullShape shape, in Vector3 position, in Quaternion orientation, int hullDataId, PhysicsLinkedListData<HullShapeData> hullData)
	{
	}

	public static void Clear(HitBoxShapesData data)
	{
	}
}
