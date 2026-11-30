using System;

namespace Tripolygon.UModelerX.Runtime
{
	[Serializable]
	public struct EdLoop
	{
		public int vertex;

		public int edge;

		public int face;

		public int uv;

		public int faceHole;

		public int radialPrev;

		public int radialNext;

		public int loopPrev;

		public int loopNext;

		public override string ToString()
		{
			return null;
		}

		public void ApplyOffset(EdElemDeadOffsetBuffers offsetBuffers)
		{
		}
	}
}
