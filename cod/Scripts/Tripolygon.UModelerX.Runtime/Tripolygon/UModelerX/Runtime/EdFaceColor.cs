using System;
using UnityEngine;

namespace Tripolygon.UModelerX.Runtime
{
	[Serializable]
	public struct EdFaceColor
	{
		[SerializeField]
		public int faceID;

		[SerializeField]
		public Color32 color32;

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
