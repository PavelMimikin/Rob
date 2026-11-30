using System;

namespace Tripolygon.UModelerX.Runtime
{
	[Serializable]
	public class ElemDeselectionCommand : ElemSelectionCommand
	{
		private void DeselectVertices(int[] vertexIDs)
		{
		}

		private void DeselectEdges(int[] edgeIDs)
		{
		}

		private void DeselectFaces(int[] faceIDs)
		{
		}

		private void Deselect()
		{
		}

		protected override void OnExecute(UMXCommandContext commandContext)
		{
		}

		protected override void OnUndo(UMXCommandContext commandContext)
		{
		}

		public ElemDeselectionCommand()
		{
		}

		public ElemDeselectionCommand(RenderableElemIDs inDeselectedElems)
		{
		}
	}
}
