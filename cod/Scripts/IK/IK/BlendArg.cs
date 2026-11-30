using UnityEngine;

namespace IK
{
	public enum BlendArg
	{
		[Range(-1f, 1f)]
		DirectionX = 1,
		[Range(-1f, 1f)]
		DirectionY = 2,
		[Range(-1f, 1f)]
		AimX = 4,
		[Range(-1f, 1f)]
		AimY = 8,
		[Range(0f, 1f)]
		Crouch = 0x10
	}
}
