using System;
using System.Collections.Generic;
using System.Numerics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Models.MathUtils;
using Models.References.Door;

namespace Models.Utils.Extensions.Door
{
	public static class DoorCollidersExtensions
	{
		public static OBB CalculateOBBForState(IReadOnlyList<SwingDoorPartDescription> swingParts, IReadOnlyList<SlideDoorPartDescription> slideParts, DoorStateDescription doorStateDescription)
		{
			return default(OBB);
		}

		private static ValueTuple<bool, AABB> UpdateAABBByDoorPartColliders(bool aabbInitialized, AABB aabb, IReadOnlyList<DoorColliderDescription> colliders, Span<float> doorPartTransformMatrix, [In][IsReadOnly] ref Quaternion doorPartOrientation)
		{
			return default(ValueTuple<bool, AABB>);
		}

		private static ValueTuple<bool, AABB> UpdateAABBByDoorPartBreakableColliders(bool aabbInitialized, AABB aabb, IReadOnlyList<DoorBreakableColliderDescription> breakableColliders, Span<float> doorPartTransformMatrix, [In][IsReadOnly] ref Quaternion doorPartOrientation)
		{
			return default(ValueTuple<bool, AABB>);
		}
	}
}
