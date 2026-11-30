using System.Runtime.CompilerServices;
using UnityEngine;

namespace IK
{
	[IsReadOnly]
	internal struct TransformBuffer
	{
		public Vector3 Position { get; set; }

		public Quaternion Orientation { get; set; }

		public ModifiedSpace ModifiedSpace { get; set; }
	}
}
