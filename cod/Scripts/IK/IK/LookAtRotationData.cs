using System;
using UnityEngine;

namespace IK
{
	[Serializable]
	public struct LookAtRotationData
	{
		[SerializeField]
		[Range(0f, 1f)]
		public float Weight;
	}
}
