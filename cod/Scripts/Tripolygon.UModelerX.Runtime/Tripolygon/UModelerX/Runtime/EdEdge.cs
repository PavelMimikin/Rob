using System;

namespace Tripolygon.UModelerX.Runtime
{
	[Serializable]
	public struct EdEdge
	{
		public int v0;

		public int v1;

		public int loop;

		public int v0DLPrevEdge;

		public int v0DLNextEdge;

		public int v1DLPrevEdge;

		public int v1DLNextEdge;

		public EEdRenderableFlag renderableFlags;

		public override string ToString()
		{
			return null;
		}

		public void ApplyOffset(EdElemDeadOffsetBuffers offsetBuffers)
		{
		}
	}
}
