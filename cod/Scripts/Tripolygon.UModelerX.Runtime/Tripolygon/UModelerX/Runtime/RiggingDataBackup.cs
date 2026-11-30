using System;
using System.Collections.Generic;
using UnityEngine;

namespace Tripolygon.UModelerX.Runtime
{
	[Serializable]
	public class RiggingDataBackup : ScriptableObject
	{
		[SerializeField]
		public Transform modelTransform;

		[SerializeField]
		public Transform rootBone;

		[SerializeField]
		public Transform skinnedMeshRendererRootBone;

		[SerializeField]
		public RiggingBoneBackup rootRiggingBone;

		[SerializeField]
		public List<RiggingBoneBackup> riggingBoneList;

		[SerializeField]
		public UMXTRS[] AllBonesPoseTRS;

		[SerializeField]
		public UMXTRS[] AllBonesPoseLocalTRS;

		[SerializeField]
		public Transform[] allBonesTransform;

		[SerializeField]
		public RiggingExtraDataCollection[] RiggingDataCollection;

		[SerializeField]
		public RiggingAllTransformPathData AllTransformNames;

		[SerializeField]
		public PathData rootBoneName;

		[SerializeField]
		public PathData skinnedMeshRendererRootBoneName;

		[SerializeField]
		public Matrix4x4[] bindBonesPose;

		[SerializeField]
		public PathData[] bindBonesName;
	}
}
