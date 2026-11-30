using System;
using System.Collections.Generic;
using UnityEngine;

namespace Tripolygon.UModelerX.Runtime
{
	[Serializable]
	public class LinearArrayPickingMesh : IElemPickerMethods
	{
		[SerializeField]
		private EdMesh mesh;

		[SerializeField]
		private LinearArrayModifier arrayModifier;

		private EditorMeshes editorMeshes;

		[SerializeField]
		private UModelerXEditableMesh modeler;

		public EdElemSelection edElemSelection;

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

		public Transform GetTM()
		{
			return null;
		}

		public EdMesh GetEdMesh()
		{
			return null;
		}

		public EditorMeshes GetEditorMeshes()
		{
			return null;
		}

		public void SetModifier(LinearArrayModifier modifier)
		{
		}

		ComputeMesh IElemPickerMethods.GetComputePickingMesh()
		{
			return default(ComputeMesh);
		}

		public EdBuildVersion GetBuildVersion()
		{
			return default(EdBuildVersion);
		}

		public void UpdateSelection(EdElemSelection selection)
		{
		}

		public Mesh GetPickingMesh(EditorMeshes.EditorMeshIndex editorMeshIndex)
		{
			return null;
		}

		public void Init(LinearArrayModifier modifier)
		{
		}

		public Vector3 GetPos(int vertexID)
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0008: Unknown result type (might be due to invalid IL or missing references)
			return default(Vector3);
		}

		public void UpdatePosition(Vector3 position)
		{
		}

		public void CopyPoint(ref Vector3 point)
		{
		}

		public void Build()
		{
		}

		public void InitOverlay()
		{
		}

		public void Render(EdElemSelection edElemSelection)
		{
		}

		public void Invalidate()
		{
		}
	}
}
