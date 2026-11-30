namespace Tripolygon.UModelerX.Runtime
{
	public class RenderableVertexIter : ElemIter
	{
		private EEdRenderableFlag filterFlag;

		private EdVertexPool vertexPool;

		public RenderableVertexIter(EdMesh inMesh, EEdRenderableFlag inFilterFlag)
			: base(null)
		{
		}

		public override bool MoveNext()
		{
			return false;
		}
	}
}
