using System;
using UnityEngine;

namespace Utils.InstancedRendering.Data
{
	[Serializable]
	public struct InstancedPrototypeLodSettings
	{
		[Range(0f, 1f)]
		public float VisiblePercent;
	}
}
