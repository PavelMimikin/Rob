using System;

namespace Tripolygon.UModelerX.Runtime
{
	[Serializable]
	public struct EdVertex
	{
		public int edge;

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
