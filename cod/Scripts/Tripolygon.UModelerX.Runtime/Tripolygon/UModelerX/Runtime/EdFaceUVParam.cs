using System;
using System.Collections.Generic;
using UnityEngine;

namespace Tripolygon.UModelerX.Runtime
{
	[Serializable]
	public struct EdFaceUVParam
	{
		[SerializeField]
		public int faceID;

		[SerializeField]
		public List<FaceUVParam> uvParams;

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
