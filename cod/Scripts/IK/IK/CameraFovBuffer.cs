using System.Runtime.CompilerServices;

namespace IK
{
	[IsReadOnly]
	internal struct CameraFovBuffer
	{
		public float Fov { get; set; }

		public Modified Modified { get; set; }
	}
}
