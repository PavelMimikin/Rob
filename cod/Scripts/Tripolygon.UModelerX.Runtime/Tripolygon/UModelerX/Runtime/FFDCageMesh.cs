using System;
using System.Collections.Generic;
using UnityEngine;

namespace Tripolygon.UModelerX.Runtime
{
	[Serializable]
	public class FFDCageMesh : IElemPickerMethods
	{
		[SerializeField]
		private UModelerXEditableMesh modeler;

		[SerializeField]
		private EdMesh mesh;

		[SerializeField]
		private FFDModifier ffdModifier;

		private EditorMeshes editorMeshes;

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

		public void OnDuplicate(FFDModifier modifier, FFDCageMesh sourceCageMesh)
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

		public Mesh GetPickingMesh(EditorMeshes.EditorMeshIndex editorMeshIndex)
		{
			return null;
		}

		public void SetModifier(FFDModifier modifier)
		{
		}

		public void Init(Vector3[] points, int segment, FFDModifier modifier)
		{
		}

		public void InitOverlay()
		{
		}

		public void CopyControlPoints(ref Vector3[] destPoints)
		{
		}

		public void Build()
		{
		}

		public void UpdateSelection(EdElemSelection selection)
		{
		}

		public void Render(EdElemSelection edElemSelection, IHandles handles)
		{
		}

		public void Invalidate()
		{
		}
	}
}
