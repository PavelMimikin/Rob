using System;
using System.Collections.Generic;
using System.Numerics;
using Models.HitBox.Data;
using Models.HitBox.Data.Shapes;
using Models.Physics.Collections.Data;
using Models.Physics.PhysicsBodies;
using Models.Physics.Shapes.Data.Hull;
using Models.Physics.Utils;

namespace Models.HitBox.Raycaster;

public static class HitBoxRaycaster
{
	private static readonly List<int> _aabbRaycastResult;

	public static void Raycast(HitBoxesData data, in Vector3 rayFrom, in Vector3 rayDirection, float rayLength, Func<int, bool> hitTypeFilter, HashSet<PhysicsBodyId> ignoreBodies, RaycastResult result)
	{
	}

	private static bool RaycastPart(HitBoxShapesData hitBoxesShapes, HitBoxShapeType shapeType, int shapeId, in Vector3 rayFrom, in Vector3 rayDirection, float rayLength, out Vector3 contactPosition, out Vector3 contactNormal, out float contactDistance)
	{
		contactPosition = default;
		contactNormal = default;
		contactDistance = default;
		return false;
	}

	private static bool RaycastSpherePart(HitBoxSphereShape[] shapes, int shapeId, in Vector3 rayFrom, in Vector3 rayDirection, float rayLength, out Vector3 contactPosition, out Vector3 contactNormal, out float contactDistance)
	{
		contactPosition = default;
		contactNormal = default;
		contactDistance = default;
		return false;
	}

	private static bool RaycastCapsulePart(HitBoxCapsuleShape[] shapes, int shapeId, in Vector3 rayFrom, in Vector3 rayDirection, float rayLength, out Vector3 contactPosition, out Vector3 contactNormal, out float contactDistance)
	{
		contactPosition = default;
		contactNormal = default;
		contactDistance = default;
		return false;
	}

	private static bool RaycastBoxPart(HitBoxBoxShape[] shapes, int shapeId, in Vector3 rayFrom, in Vector3 rayDirection, float rayLength, out Vector3 contactPosition, out Vector3 contactNormal, out float contactDistance)
	{
		contactPosition = default;
		contactNormal = default;
		contactDistance = default;
		return false;
	}

	private static bool RaycastHullPart(HitBoxHullShape[] shapes, PhysicsLinkedListData<HullShapeData> hullData, int shapeId, in Vector3 rayFrom, in Vector3 rayDirection, float rayLength, out Vector3 contactPosition, out Vector3 contactNormal, out float contactDistance)
	{
		contactPosition = default;
		contactNormal = default;
		contactDistance = default;
		return false;
	}
}
