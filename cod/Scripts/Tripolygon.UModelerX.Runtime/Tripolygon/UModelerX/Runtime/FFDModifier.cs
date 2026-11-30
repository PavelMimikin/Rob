using System;
using UnityEngine;

namespace Tripolygon.UModelerX.Runtime
{
	public abstract class FFDModifier : OperatorModifier
	{
		[Serializable]
		public struct Properties
		{
			[HideInInspector]
			public Vector3[] Points;

			[HideInInspector]
			public Vector3 BoundMin;

			[HideInInspector]
			public Vector3 BoundMax;
		}

		[SerializeField]
		public Properties properties;

		[SerializeField]
		private FFDCageMesh cageMesh;

		private EdMesh inputMesh;

		public abstract int CageSegment { get; }

		public FFDCageMesh CageMesh
		{
			get
			{
				return null;
			}
		}

		public EdMesh InputMesh
		{
			get
			{
				return null;
			}
		}

		public FFDCageMeshSelection CageMeshSelection { get; set; }

		public override EdElemSelection GetSelection()
		{
			return null;
		}

		public EdMesh GetPickingMesh()
		{
			return null;
		}

		public override EditorMeshes GetEditorMeshes()
		{
			return null;
		}

		protected override void OnEnter()
		{
		}

		protected override void OnEnabled(EventArgs e)
		{
		}

		private void Init(EdMesh inputMesh)
		{
		}

		private void InitSeletionHighlight()
		{
		}

		private void InitCageMeshProperties(Bounds bound)
		{
		}

		public override void OnDuplicate(UModelerXEditableMesh modelerMesh, string sourceName)
		{
		}

		private Vector3[] DefaultPoints(Vector3 boundMin, Vector3 boundMax, int segment)
		{
			return null;
		}

		private Bounds GetBound(EdMesh edMesh)
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0008: Unknown result type (might be due to invalid IL or missing references)
			return default(Bounds);
		}

		public void ResetProperties()
		{
		}

		protected override void AdditionalCheck(ref EdBuildHint hint)
		{
		}

		public override EdMesh Operate(EdMesh inputMesh, ref bool bTopologyChanged, ref EdBuildHint hint)
		{
			return null;
		}

		public override EdMesh Operate(EdMesh inputMesh, EdBuildHint hint)
		{
			return null;
		}

		protected override void OnAfterDeserialize()
		{
		}

		protected override void OnInitialize()
		{
		}

		protected override void OnTransformAllElement(Matrix4x4 applyMatrix4x4)
		{
		}
	}
}
