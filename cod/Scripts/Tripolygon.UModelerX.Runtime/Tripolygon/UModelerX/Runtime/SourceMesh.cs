using System;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.Serialization;

namespace Tripolygon.UModelerX.Runtime
{
	[Serializable]
	public class SourceMesh : ScriptableObject, IUMXBuildObject, ISerializationCallbackReceiver, IElemPickerMethods
	{
		public Action TreeViewSelectionChange;

		public RiggingMeshRender riggingMeshRender;

		[SerializeField]
		private EdMesh edMesh;

		[SerializeField]
		private string sourceGUID;

		private EdMesh operatedEdMesh;

		[SerializeField]
		[FormerlySerializedAs("lastOperatedBuidVersion")]
		private EdBuildVersion lastOperatedBuildVersion;

		[SerializeField]
		private RenderableMesh renderableMesh;

		[SerializeField]
		private EdElemSelection elemSelection;

		public List<string> materialsPath;

		[SerializeField]
		private bool enableRiggingData;

		[SerializeField]
		private RiggingData riggingData;

		[SerializeField]
		public List<int> SelectedIDs;

		[SerializeField]
		public int LastClickedID;

		[SerializeField]
		public List<int> ExpandedIDs;

		private UModelerXEditableMesh Modeler;

		private EdMesh saveTemporary;

		private EditorMeshes editorMeshes;

		private EdBuildVersion buildRenderableTemp;

		private bool applyAnimation;

		public RiggingData RiggingData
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

		public Transform SkinedMeshRendererRootBone
		{
			get
			{
				return null;
			}
		}

		public bool EnableRiggingData
		{
			get
			{
				return false;
			}
		}

		public Transform SelectedAllBone
		{
			get
			{
				return null;
			}
		}

		public Transform SelectSymmetricBone
		{
			get
			{
				return null;
			}
		}

		public int SelectedAllBoneIndex
		{
			get
			{
				return 0;
			}
		}

		public RiggingMeshRender RiggingMeshRender
		{
			get
			{
				return null;
			}
		}

		public Transform RootBoneField
		{
			get
			{
				return null;
			}
		}

		public Transform SkinedMeshRendererRootBoneField
		{
			get
			{
				return null;
			}
		}

		public MaterialCollection Materials
		{
			get
			{
				return null;
			}
		}

		public int CurrentMaterialIndex
		{
			get
			{
				return 0;
			}
			set
			{
			}
		}

		public ref EdBuildVersion MeshBuildVersion
		{
			get
			{
				throw null;
			}
		}

		public ref EdBuildVersion OperatedBuildVersion
		{
			get
			{
				throw null;
			}
		}

		public EdElemSelection ElemSelection
		{
			get
			{
				return null;
			}
		}

		bool IElemPickerMethods.ApplyAnimation
		{
			get
			{
				return false;
			}
		}

		public List<int> OnlyVertices
		{
			get
			{
				return null;
			}
		}

		public List<int> OnlyEdges
		{
			get
			{
				return null;
			}
		}

		public EdBuildVersion RenderableBuildVersion
		{
			get
			{
				return default(EdBuildVersion);
			}
			set
			{
			}
		}

		public event EventHandler RiggingAcivate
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

		public event EventHandler RiggingBindUpdated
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

		public event EventHandler RiggingSelectionUpdated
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

		public event EventHandler RiggingBoneExcludeWeightChanged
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

		public event EventHandler RiggingBoneIKTargetChanged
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

		internal void OnDuplicate(UModelerXEditableMesh inModeler)
		{
		}

		public void LoadRiggingData()
		{
		}

		public void InitRiggingTrasnform()
		{
		}

		public void EnableRigging(Transform inModelTransform, Transform inRootBone = null, Transform inSkinnedMeshRendererRootBoneRootBone = null)
		{
		}

		public void DisableRigging()
		{
		}

		private static List<Transform> GetBoneParentChain(Transform bone)
		{
			return null;
		}

		private static bool IsSymmetricParentChain(List<Transform> chainA, List<Transform> chainB)
		{
			return false;
		}

		private void InitRiggingMeshResoruce()
		{
		}

		public void UpdateRiggingBuild(bool bTopologyChanged = false)
		{
		}

		private void RiggingActivate()
		{
		}

		public void ClearRiggingData()
		{
		}

		private void RiggingData_RiggingRootBoneChanged(object sender, EventArgs e)
		{
		}

		public bool IsDetectRiggingChange()
		{
			return false;
		}

		private void UpdateBoneData()
		{
		}

		public void UpdateDefaultBindBoneWeight()
		{
		}

		public void SelectChanged(IEnumerable<Transform> bones)
		{
		}

		public void UpdateSymmetry(bool symmetryMode)
		{
		}

		public void SetBoneExcludeWeight(int selectedBoneIndex, bool value)
		{
		}

		public void SetIKTarget(Transform bone, bool value)
		{
		}

		private static Vector3 PointOnLine(Vector3 p1, Vector3 p2, Vector3 p)
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0008: Unknown result type (might be due to invalid IL or missing references)
			return default(Vector3);
		}

		public void UpdatetPolePosition(int selectedBoneIndex, Vector3 position)
		{
		}

		public void OnSelectChanged()
		{
		}

		internal void OnRiggingActivated(EventArgs e)
		{
		}

		private void OnRiggingUpdated(EventArgs e)
		{
		}

		public void OnRootBoneChanged(EventArgs e)
		{
		}

		private void RootBoneChanged()
		{
		}

		public void UModelerizeBonesData(Transform sourceRootBone, Transform newRootbone, Transform newSkinnedMeshRootbone, Transform[] bindSourceBones, Matrix4x4[] bindPoses)
		{
		}

		public void BuildBindPoses()
		{
		}

		public void SetPoseTRS(PathData[] bonePathes, Matrix4x4[] defulatPoses, Transform[] bindSourceBones)
		{
		}

		public void ResetPoses()
		{
		}

		public void UpdateRiggingMeshRender()
		{
		}

		private void CompileRiggingMesh(EdBuildHint inHint)
		{
		}

		internal void Initialize(UModelerXEditableMesh inModeler)
		{
		}

		private void Materials_CollectionChanged(object sender, NotifyCollectionChangedEventArgs e)
		{
		}

		internal void Release()
		{
		}

		public UModelerXEditableMesh GetModeler()
		{
			return null;
		}

		public void SetModeler(UModelerXEditableMesh inModeler)
		{
		}

		public bool CheckEdMesh()
		{
			return false;
		}

		public void InitailizeEdMesh()
		{
		}

		public EdMesh GetEdMesh()
		{
			return null;
		}

		public Transform GetTM()
		{
			return null;
		}

		public RenderableMesh GetRenderableMesh()
		{
			return null;
		}

		internal RenderableMesh GetOldRenderableMesh()
		{
			return null;
		}

		internal void ResetOldRenderableMesh()
		{
		}

		internal void SetOldRenderableMesh(RenderableMesh renderableMesh)
		{
		}

		private string GetRendererGUID()
		{
			return null;
		}

		private SourceMesh()
		{
		}

		public void Clone(SourceMesh destMesh)
		{
		}

		public void PrepareSaveMesh()
		{
		}

		public void DoneSaveMesh()
		{
		}

		private void InitMeshResources()
		{
		}

		public EdMesh GetOperatedEdMesh()
		{
			return null;
		}

		public void SetOperatedMesh(EdMesh edMesh)
		{
		}

		public void SetOperatedBuildVersion()
		{
		}

		public void SetOperatedBuildVersion(EdBuildVersion inVersion)
		{
		}

		public void InitVersion()
		{
		}

		void ISerializationCallbackReceiver.OnBeforeSerialize()
		{
		}

		void ISerializationCallbackReceiver.OnAfterDeserialize()
		{
		}

		ComputeMesh IElemPickerMethods.GetComputePickingMesh()
		{
			return default(ComputeMesh);
		}

		public void SetDirty(UMXCommandModificationType inModificationType, EdBuildHint inHint)
		{
		}

		public EdElemSelection GetSelection()
		{
			return null;
		}

		public EditorMeshes GetEditorMeshes()
		{
			return null;
		}

		public EdBuildVersion GetBuildVersion()
		{
			return default(EdBuildVersion);
		}

		public Dictionary<int, int> JoinMaterial(List<Material> sourceMaterials)
		{
			return null;
		}

		public void UpdateBoneIndices(bool edMeshBuild)
		{
		}

		public void UpdateBuildVersion(ref EdBuildHint inHint)
		{
		}

		public void ComplieOperatedMesh(EdBuildHint inHint)
		{
		}

		public virtual Mesh GetFaceEditorMesh()
		{
			return null;
		}

		public void Build(bool bTopologyChanged)
		{
		}

		public void Build(EdBuildHint hint)
		{
		}

		Transform IElemPickerMethods.GetTM()
		{
			return null;
		}

		public Mesh GetPickingMesh(EditorMeshes.EditorMeshIndex editorMeshIndex)
		{
			return null;
		}

		internal bool IsUsed()
		{
			return false;
		}
	}
}
