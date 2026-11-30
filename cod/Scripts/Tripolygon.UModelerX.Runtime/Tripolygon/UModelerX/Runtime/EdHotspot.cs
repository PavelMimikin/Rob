using System;
using UnityEngine;

namespace Tripolygon.UModelerX.Runtime
{
	[Serializable]
	public struct EdHotspot
	{
		[SerializeField]
		public int faceID;

		[SerializeField]
		public byte uvChannel;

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
