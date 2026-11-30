using System;

namespace Tripolygon.UModelerX.Runtime
{
	[Serializable]
	public struct EdFace
	{
		public int entryLoop;

		public int entryHole;

		public EEdRenderableFlag renderableFlags;

		public int smoothingMask;

		public byte unwrappedChannel;

		public int matID;

		public override string ToString()
		{
			return null;
		}

		public void ApplyOffset(EdElemDeadOffsetBuffers offsetBuffers)
		{
		}
	}
}
