using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.Serialization;

namespace Tripolygon.UModelerX.Runtime
{
	[Serializable]
	public class RiggingData
	{
		[Serializable]
		public class BoneBuildData
		{
			public Vector3[] guidePoint;

			public int[] midInfo5;

			public int[] guideLine;

			public string[] boneName;

			public int[] symmetryInfo;

			public Transform rootBone;

			public Vector3[] midPoint;
		}

		[SerializeField]
		private BoneBuildData _boneBuildData;

		[SerializeField]
		public Transform modelTransform;

		[SerializeField]
		private Transform rootBone;

		[SerializeField]
		private Transform skinnedMeshRendererRootBone;

		[SerializeField]
		private RiggingBoneTree boneTree;

		[SerializeField]
		[FormerlySerializedAs("bindAllPosesTRS")]
		public UMXTRS[] AllBonesPoseTRS;

		[SerializeField]
		private UMXTRS[] allBonesPoseLocalTRS;

		[SerializeField]
		[FormerlySerializedAs("bindAllTransform")]
		private Transform[] allBonesTransform;

		[SerializeField]
		private RiggingExtraDataCollection[] riggingExtraDataCollection;

		[SerializeField]
		private AvatarData avatarData;

		private HumanDescription humanDescription;

		[SerializeField]
		[FormerlySerializedAs("bindAllPosesNames")]
		public PathData[] allBonesPoseName;

		[SerializeField]
		public RiggingAllTransformPathData AllTransformNames;

		[SerializeField]
		public PathData rootBoneName;

		[SerializeField]
		[FormerlySerializedAs("bindPoses")]
		public Matrix4x4[] bindBonesPose;

		[SerializeField]
		[FormerlySerializedAs("boneNames")]
		public PathData[] bindBonesName;

		public BoneBuildData boneBuildData
		{
			get
			{
				return null;
			}
		}

		public Transform RootBone
		{
			get
			{
				return null;
			}
		}

		public Transform SkinnedMeshRendererRootBone
		{
			get
			{
				return null;
			}
		}

		public RiggingBoneTree BoneTree
		{
			get
			{
				return null;
			}
		}

		public Transform[] AllBonesTransform
		{
			get
			{
				return null;
			}
		}

		public int AllBonesPoseLocalTRSLength
		{
			get
			{
				return 0;
			}
		}

		public UMXTRS[] AllBonesPoseLocalTRS
		{
			get
			{
				return null;
			}
		}

		public AvatarData AvatarData
		{
			get
			{
				return null;
			}
		}

		public RiggingExtraDataCollection[] RiggingExtraDataCollection
		{
			get
			{
				return null;
			}
		}

		public HumanDescription HumanDescription
		{
			get
			{
				//IL_0002: Unknown result type (might be due to invalid IL or missing references)
				//IL_0008: Unknown result type (might be due to invalid IL or missing references)
				return default(HumanDescription);
			}
			set
			{
			}
		}

		public event EventHandler RiggingBoneBuildUpdate
		{
			[CompilerGenerated]
			add
			{
			}
			[CompilerGenerated]
			remove
			{
			}
		}

		public event EventHandler RiggingRootBoneChanged
		{
			[CompilerGenerated]
			add
			{
			}
			[CompilerGenerated]
			remove
			{
			}
		}

		public event EventHandler RiggingExtraDataChanged
		{
			[CompilerGenerated]
			add
			{
			}
			[CompilerGenerated]
			remove
			{
			}
		}

		public void ClearRiggingData()
		{
		}

		public void OnDuplicate(Transform inModelTransform)
		{
		}

		internal void LoadRiggingData(Transform inModelTransform)
		{
		}

		internal void InitTransformsFromBoneNames(Transform inModelTransform)
		{
		}

		internal void InitRootBoneName(Transform inModelTransform)
		{
		}

		internal void InitTransformsFromBoneNames()
		{
		}

		internal void ReindexBindBones(EdMesh edMesh)
		{
		}

		public RiggingDataBackup GetBackupRiggingData()
		{
			return null;
		}

		public void RestoreRiggingData(RiggingDataBackup backupData)
		{
		}

		public void UpdateBoneBuildData(Vector3[] points, Vector3[] midpoint, int[] lines, string[] boneNames, int[] midinfo, int[] symmetry, Vector3 pivot, Transform rootbone)
		{
		}

		public void ResetBoneBuildData()
		{
		}

		public void UpdateBonePoint(int index, Vector3 pos)
		{
		}

		public Vector3 GetBoneBuildPoint(int index)
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0008: Unknown result type (might be due to invalid IL or missing references)
			return default(Vector3);
		}

		public void SetTranform(Transform inModelTransform, Transform inRootBone)
		{
		}

		public void SetTranform(Transform inModelTransform, Transform inRootBone, Transform inSkinnedMeshRendererRootBoneRootBone)
		{
		}

		public void SetSkinnedMeshRendererRootTranform(Transform inSkinnedMeshRendererRootBoneRootBone)
		{
		}

		public void BuildBoneTree()
		{
		}

		public void SetBindBonesName(Transform anotherRootBone, List<Transform> boneTransforms)
		{
		}

		public void SetBindBonesName(List<Transform> boneTransforms)
		{
		}

		public PathData[] GetBonesPathData(List<Transform> boneTransforms)
		{
			return null;
		}

		public void SetAllBones()
		{
		}

		public int GetBoneIndex(Transform targetBone)
		{
			return 0;
		}

		public int GetRootBoneIndex()
		{
			return 0;
		}

		public int GetBoneIndex(string name)
		{
			return 0;
		}

		public int FindUMXTRSIndex(PathData newBoneName)
		{
			return 0;
		}

		private int GetChildBoneCounts(Transform searchTransform)
		{
			return 0;
		}

		public void ResetEnvelopes(int index)
		{
		}

		public UMXTRS[] GetPosesData()
		{
			return null;
		}

		public void RebindDefaultPoses()
		{
		}

		public void RegenarationLocalTrasnform()
		{
		}

		public void AllocAllBonesPoseLocalTRS()
		{
		}

		public void ResetAllBonesPoseLocalTRS()
		{
		}

		public void SetPoseTRS(PathData[] bonePathes, Matrix4x4[] defulatPoses, Transform[] bindSourceBones)
		{
		}

		internal void InitExtraData(int dataCount)
		{
		}

		protected void UpdateExtraData()
		{
		}

		public void ResetPoses()
		{
		}

		public HumanDescription? GetHumanDescription()
		{
			return null;
		}

		public HumanDescription AddHumanBoneByTrnasformNames(UModelerXEditableMesh modelerMesh, HumanDescription humanDescription)
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0008: Unknown result type (might be due to invalid IL or missing references)
			return default(HumanDescription);
		}

		private int GetHumanBoneIndex(string boneName)
		{
			return 0;
		}

		public RiggingData Clone()
		{
			return null;
		}

		public void Copy(RiggingData source)
		{
		}

		public PathData GetRootBoneName()
		{
			return default(PathData);
		}

		public PathData GetSkinnedMeshRendererRootBoneName()
		{
			return default(PathData);
		}

		public T FindExtraData<T>(Predicate<T> predicate) where T : class, IRiggingBoneExtraData
		{
			return null;
		}

		public bool IsDetectChange(UModelerXEditableMesh modeler)
		{
			return false;
		}

		public void RemapRiggingData()
		{
		}

		public int[] Remapping(RiggingData sourceRiggingData)
		{
			return null;
		}
	}
}
