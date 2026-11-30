using System;
using UnityEngine;

namespace Tripolygon.UModelerX.Runtime
{
	[Serializable]
	public class ElemSelectionCommand : ElemSelectionCommandCommon
	{
		[field: SerializeField]
		public int[] VertexIDs { get; set; }

		[field: SerializeField]
		public int[] EdgeIDs { get; set; }

		[field: SerializeField]
		public int[] FaceIDs { get; set; }

		[field: SerializeField]
		public int[] VertexGroupIDs { get; set; }

		[field: SerializeField]
		public int[] EdgeGroupIDs { get; set; }

		[field: SerializeField]
		public int[] FaceGroupIDs { get; set; }

		private void SelectVertices(int[] vertexIDs)
		{
		}

		private void SelectEdges(int[] edgeIDs)
		{
		}

		private void SelectFaces(int[] faceIDs)
		{
		}

		private void Select()
		{
		}

		protected override void OnExecute(UMXCommandContext commandContext)
		{
		}

		protected override void OnUndo(UMXCommandContext commandContext)
		{
		}

		public ElemSelectionCommand()
		{
		}

		public ElemSelectionCommand(RenderableElemIDs inSelectedElems)
		{
		}
	}
}
