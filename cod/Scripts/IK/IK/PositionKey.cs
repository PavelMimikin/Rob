using System;
using UnityEngine;

namespace IK
{
	[Serializable]
	public class PositionKey : AnimationPropertyKey
	{
		[SerializeField]
		public Vector3 Position;
	}
}
