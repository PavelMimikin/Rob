using System.Collections.Generic;
using UnityEngine;

namespace Tripolygon.UModelerX.Runtime
{
	public static class CollectionCacheManager
	{
		private static CollectionCacheContainer<bool> boolContainer;

		private static CollectionCacheContainer<Vector2> vector2Container;

		private static CollectionCacheContainer<Vector3> vector3Container;

		private static CollectionCacheContainer<Vector4> vector4Container;

		private static CollectionCacheContainer<int> ElemIDTypeContainer;

		private static CollectionCacheContainer<Color32> color32Container;

		private static CollectionCacheContainer<int, int> ElemIDtoElemIDTypeContainer;

		public static bool[] GetBoolArray(int capacity)
		{
			return null;
		}

		public static Vector2[] GetVector2Array(int capacity)
		{
			return null;
		}

		public static Vector3[] GetVector3Array(int capacity)
		{
			return null;
		}

		public static Vector4[] GetVector4Array(int capacity)
		{
			return null;
		}

		public static Color32[] GetColor32Array(int capacity)
		{
			return null;
		}

		public static int[] GetIntArray(int capacity)
		{
			return null;
		}

		public static List<Vector2> GetVector2List()
		{
			return null;
		}

		public static List<Vector3> GetVector3List()
		{
			return null;
		}

		public static List<Vector4> GetVector4List()
		{
			return null;
		}

		public static List<Color32> GetColor32List()
		{
			return null;
		}

		public static List<int> GetElemIDTypeList()
		{
			return null;
		}

		public static HashSet<int> GetElemIDTypeHashSet()
		{
			return null;
		}

		public static Dictionary<int, int> GetElemIDtoElemIDTypeContainer()
		{
			return null;
		}

		public static void Clear()
		{
		}
	}
}
