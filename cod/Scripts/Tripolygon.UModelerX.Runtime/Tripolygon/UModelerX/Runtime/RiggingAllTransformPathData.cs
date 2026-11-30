using System;
using UnityEngine;

namespace Tripolygon.UModelerX.Runtime
{
	[Serializable]
	public struct RiggingAllTransformPathData
	{
		[SerializeField]
		public PathData[] allBonesPoseName;

		[SerializeField]
		public PathData rootBoneName;

		[SerializeField]
		public PathData skinnedMeshRendererRootBoneName;

		public void MakeAllBoneNames(Transform inModelerRootTransform, Transform inRootBone, Transform inSkinnedMeshRendererRootBoneName)
		{
		}

		public void Clear()
		{
		}

		public RiggingAllTransformPathData Clone()
		{
			return default(RiggingAllTransformPathData);
		}

		public void Copy(RiggingAllTransformPathData source)
		{
		}

		public void SetAllBoneNames(RiggingBoneTree boneTree)
		{
		}

		public void SetRootBoneName(PathData inRootBoneName, PathData inSkinnedMeshRendererRootBoneName)
		{
		}

		public bool Equal(RiggingAllTransformPathData target)
		{
			return false;
		}

		public override string ToString()
		{
			return null;
		}

		internal int IndexOf(PathData boneName)
		{
			return 0;
		}

		internal int IndexOf(string boneName)
		{
			return 0;
		}
	}
}
