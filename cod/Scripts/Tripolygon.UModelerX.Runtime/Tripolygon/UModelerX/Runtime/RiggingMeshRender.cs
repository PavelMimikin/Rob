using System.Collections.Generic;
using UnityEngine;

namespace Tripolygon.UModelerX.Runtime
{
	public class RiggingMeshRender
	{
		public const float radiusRatio = 0.1f;

		private UModelerXEditableMesh modeler;

		public bool IsFaceRender;

		public bool IsVertexRender;

		public bool IsBoneRender;

		public bool IsBoneNameRender;

		private RiggingBoneTree boneTree;

		private EdElemSelection edElemSelection;

		public Transform selectedBone;

		public Transform symmetricBone;

		private Vector3[] pyramid;

		private int[] pyramidIndices;

		public Transform GetTM()
		{
			return null;
		}

		public EdMesh GetEdMesh()
		{
			return null;
		}

		public SourceMesh GetSourceMesh()
		{
			return null;
		}

		public EditorMeshes GetEditorMeshes()
		{
			return null;
		}

		public EdElemSelection GetSelection()
		{
			return null;
		}

		public void SetModeler(UModelerXEditableMesh modelerMesh)
		{
		}

		public void UpdateOverlayVertexEdMesh(EdElemSelection selection)
		{
		}

		private void RenderBone(IHandles handles, Matrix4x4 inverseMatrix, List<RiggingBoneTree.RiggingBone> riggingBones, RiggingBoneTree.RiggingBone riggingBone, float defaultSize)
		{
		}

		public void Render(Camera camera, IHandles handles, bool applyAnimation, bool backFaceSelect)
		{
		}

		public void SetBoneTree(RiggingBoneTree inBoneTree)
		{
		}

		public void Invalidate()
		{
		}
	}
}
