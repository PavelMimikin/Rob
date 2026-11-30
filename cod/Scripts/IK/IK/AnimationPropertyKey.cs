using UnityEngine;

namespace IK
{
	public abstract class AnimationPropertyKey
	{
		[SerializeField]
		[Range(0f, 1f)]
		public float Time;
	}
}
