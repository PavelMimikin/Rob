using System;
using UnityEngine;

namespace Tripolygon.UModelerX.Runtime
{
	[Serializable]
	public struct EdEdgeFlag
	{
		[SerializeField]
		public int edgeID;

		[SerializeField]
		public EdgeFlag edgeFlag;

		public int linkedElementID
		{
			get
			{
				return 0;
			}
		}

		internal void ApplyOffset(EdElemDeadOffsetBuffers offsetBuffers)
		{
		}
	}
}
