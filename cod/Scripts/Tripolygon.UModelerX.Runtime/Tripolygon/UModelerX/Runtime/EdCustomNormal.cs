using System;
using UnityEngine;

namespace Tripolygon.UModelerX.Runtime
{
	[Serializable]
	public struct EdCustomNormal
	{
		[SerializeField]
		public int loopID;

		[SerializeField]
		public Quaternion customNormal;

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
