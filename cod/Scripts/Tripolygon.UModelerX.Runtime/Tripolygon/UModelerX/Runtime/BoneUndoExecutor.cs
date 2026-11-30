using System.Collections.Generic;
using UnityEngine;

namespace Tripolygon.UModelerX.Runtime
{
	public class BoneUndoExecutor
	{
		public static void RenameGameObject(GameObject renameObject, string boneName)
		{
		}

		public static List<Transform> GetAllTransform(Transform targetTransform)
		{
			return null;
		}

		public static List<Transform> GetAllParents(Transform targetTransform)
		{
			return null;
		}

		public static Transform GetCommonAncestor(IEnumerable<Transform> transforms)
		{
			return null;
		}

		private static List<Transform> GetPathToRoot(Transform transform)
		{
			return null;
		}

		public static void MoveBone(Transform inTransform, Transform inParentTransform, bool worldPositionStay)
		{
		}

		public static void DestroyAllChildBoneWitoutUModelerX(Transform inDeleteTransform, Transform dontDeleteTransform)
		{
		}

		public static Transform ReplaceBoneTree(Transform inSourceRootTransform, Transform inSourceTargetTransform, Transform inReplaceTransform)
		{
			return null;
		}

		public static void CopyBoneTree(Transform inRootBoneTransform, Transform inDestTransform)
		{
		}

		public static void DeleteBone(Transform inDeleteTransform)
		{
		}

		public static void RemoveBone(Transform inRemoveTransform)
		{
		}

		public static Transform CreateObject(Transform inParentTransform, string inBoneName, Vector3 position, Quaternion rotation, Vector3 scale, bool worldPositionStay)
		{
			return null;
		}

		private static void DeleteObject(Transform bone, bool moveBonePosition)
		{
		}

		public static void DeleteAllChildObject(Transform parent)
		{
		}
	}
}
