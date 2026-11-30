using System.Collections.Generic;
using UnityEngine;

namespace IK
{
	public abstract class AnimationPropertyNode<T> : AnimationProperty where T : AnimationPropertyKey
	{
		[SerializeField]
		public List<T> AnimationKeys;
	}
}
