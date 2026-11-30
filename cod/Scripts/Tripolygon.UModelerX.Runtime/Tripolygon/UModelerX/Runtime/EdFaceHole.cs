using System;

namespace Tripolygon.UModelerX.Runtime
{
	[Serializable]
	public struct EdFaceHole
	{
		public int face;

		public int entryLoop;

		public int nextHole;

		public int prevHole;

		public override string ToString()
		{
			return null;
		}

		public void ApplyOffset(EdElemDeadOffsetBuffers offsetBuffers)
		{
		}
	}
}
