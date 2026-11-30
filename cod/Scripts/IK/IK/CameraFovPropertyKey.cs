using System;
using UnityEngine;

namespace IK
{
	[Serializable]
	public class CameraFovPropertyKey : AnimationPropertyKey
	{
		[SerializeField]
		public float FOV;
	}
}
