using System;
using System.Collections.Generic;
using System.Numerics;
using Models.MathUtils;
using Models.References.Door;

namespace Models.Utils.Extensions.Door;

public static class DoorCollidersExtensions
{
	public static OBB CalculateOBBForState(IReadOnlyList<SwingDoorPartDescription> swingParts, IReadOnlyList<SlideDoorPartDescription> slideParts, DoorStateDescription doorStateDescription)
	{
		return default;
	}

	private static (bool, AABB) UpdateAABBByDoorPartColliders(bool aabbInitialized, AABB aabb, IReadOnlyList<DoorColliderDescription> colliders, Span<float> doorPartTransformMatrix, in Quaternion doorPartOrientation)
	{
		return default;
	}

	private static (bool, AABB) UpdateAABBByDoorPartBreakableColliders(bool aabbInitialized, AABB aabb, IReadOnlyList<DoorBreakableColliderDescription> breakableColliders, Span<float> doorPartTransformMatrix, in Quaternion doorPartOrientation)
	{
		return default;
	}
}
