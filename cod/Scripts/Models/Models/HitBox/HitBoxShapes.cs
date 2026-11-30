using System.Numerics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Models.HitBox.Data;
using Models.HitBox.Data.Shapes;
using Models.Physics.Collections.Data;
using Models.Physics.Shapes.Data.Hull;

namespace Models.HitBox
{
	public static class HitBoxShapes
	{
		public static int AddSphereShape(HitBoxShapesData data, [In][IsReadOnly] ref Vector3 position, float radius)
		{
			return 0;
		}

		public static int AddCapsuleShape(HitBoxShapesData data, [In][IsReadOnly] ref Vector3 position, [In][IsReadOnly] ref Vector3 up, float radius, float length)
		{
			return 0;
		}

		public static int AddBoxShape(HitBoxShapesData data, [In][IsReadOnly] ref Vector3 position, [In][IsReadOnly] ref Quaternion orientation, float width, float height, float length)
		{
			return 0;
		}

		public static int AddHullShape(HitBoxShapesData data, [In][IsReadOnly] ref Vector3 position, [In][IsReadOnly] ref Quaternion orientation, int hullDataId)
		{
			return 0;
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static int AddHullData(HitBoxShapesData data, [In][IsReadOnly] ref HullShapeData hullData)
		{
			return 0;
		}

		private static void SetSphereShape(ref HitBoxSphereShape shape, [In][IsReadOnly] ref Vector3 position, float radius)
		{
		}

		private static void SetCapsuleShape(ref HitBoxCapsuleShape shape, [In][IsReadOnly] ref Vector3 position, [In][IsReadOnly] ref Vector3 up, float radius, float length)
		{
		}

		private static void SetBoxShape(ref HitBoxBoxShape shape, [In][IsReadOnly] ref Vector3 position, [In][IsReadOnly] ref Quaternion orientation, float width, float height, float length)
		{
		}

		private static void SetHullShape(ref HitBoxHullShape shape, [In][IsReadOnly] ref Vector3 position, [In][IsReadOnly] ref Quaternion orientation, int hullDataId, PhysicsLinkedListData<HullShapeData> hullData)
		{
		}

		public static void Clear(HitBoxShapesData data)
		{
		}
	}
}
