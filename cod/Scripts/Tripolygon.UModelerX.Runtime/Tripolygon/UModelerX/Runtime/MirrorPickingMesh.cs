using System;
using System.Collections.Generic;
using UnityEngine;

namespace Tripolygon.UModelerX.Runtime
{
	[Serializable]
	public class MirrorPickingMesh : IElemPickerMethods
	{
		[SerializeField]
		private EdMesh mesh;

		private EditorMeshes editorMeshes;

		[SerializeField]
		private UModelerXEditableMesh modeler;

		private EdElemSelection edElemSelection;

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

		public UModelerXEditableMesh GetModeler()
		{
			return null;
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

		ComputeMesh IElemPickerMethods.GetComputePickingMesh()
		{
			return default(ComputeMesh);
		}

		public Mesh GetPickingMesh(EditorMeshes.EditorMeshIndex editorMeshIndex)
		{
			return null;
		}

		public EdBuildVersion GetBuildVersion()
		{
			return default(EdBuildVersion);
		}

		public void SetModifier(UMXModifier modifier)
		{
		}

		public void SetEdMesh(UMXModifier modifier, EdMesh sourceMesh, EdElemSelection edElemSelection)
		{
		}

		public void Render(EdElemSelection edElemSelection)
		{
		}
	}
}
