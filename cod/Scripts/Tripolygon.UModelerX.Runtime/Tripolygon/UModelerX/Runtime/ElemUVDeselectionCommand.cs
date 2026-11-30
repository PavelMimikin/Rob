using System;

namespace Tripolygon.UModelerX.Runtime
{
	[Obsolete("Selection - Substract 사용")]
	public class ElemUVDeselectionCommand : ElemSelectionCommand
	{
		public ElemUVDeselectionCommand()
		{
		}

		public ElemUVDeselectionCommand(RenderableElemIDs inDeselectedElems)
		{
		}

		private void DeselectVertices(int[] vertexIDs)
		{
		}

		private void DeselectEdges(int[] edgeIDs)
		{
		}

		private void DeselectFaces(int[] faceIDs)
		{
		}

		private void DeselectUVs(int[] uvIDs)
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
	}
}
