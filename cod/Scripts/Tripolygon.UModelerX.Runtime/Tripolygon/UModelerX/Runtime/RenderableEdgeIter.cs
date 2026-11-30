namespace Tripolygon.UModelerX.Runtime
{
	public class RenderableEdgeIter : ElemIter
	{
		private EEdRenderableFlag filterFlag;

		private EdEdgePool edgePool;

		public RenderableEdgeIter(EdMesh inMesh, EEdRenderableFlag inFilterFlag)
			: base(null)
		{
		}

		public override bool MoveNext()
		{
			return false;
		}
	}
}
