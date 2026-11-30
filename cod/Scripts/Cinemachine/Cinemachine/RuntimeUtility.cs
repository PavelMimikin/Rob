using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using UnityEngine;

namespace Cinemachine
{
	[DocumentationSorting(DocumentationSortingAttribute.Level.Undoc)]
	public static class RuntimeUtility
	{
		private static RaycastHit[] s_HitBuffer;

		private static int[] s_PenetrationIndexBuffer;

		private static SphereCollider s_ScratchCollider;

		private static GameObject s_ScratchColliderGameObject;

		public static void DestroyObject(Object obj)
		{
		}

		public static bool IsPrefab(GameObject gameObject)
		{
			return false;
		}

		public static bool RaycastIgnoreTag(Ray ray, out RaycastHit hitInfo, float rayLength, int layerMask, [In][IsReadOnly] ref string ignoreTag)
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			hitInfo = default(RaycastHit);
			return false;
		}

		public static bool SphereCastIgnoreTag(Vector3 rayStart, float radius, Vector3 dir, out RaycastHit hitInfo, float rayLength, int layerMask, [In][IsReadOnly] ref string ignoreTag)
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			hitInfo = default(RaycastHit);
			return false;
		}

		internal static SphereCollider GetScratchCollider()
		{
			return null;
		}

		internal static void DestroyScratchCollider()
		{
		}

		public static AnimationCurve NormalizeCurve(AnimationCurve curve, bool normalizeX, bool normalizeY)
		{
			return null;
		}
	}
}
