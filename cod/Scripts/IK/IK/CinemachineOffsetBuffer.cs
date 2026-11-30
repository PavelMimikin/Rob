using System.Runtime.CompilerServices;
using UnityEngine;

namespace IK
{
	[IsReadOnly]
	internal struct CinemachineOffsetBuffer
	{
		public Vector3 Offset { get; set; }

		public Modified Modified { get; set; }
	}
}
