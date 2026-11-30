using System;
using UnityEngine;

namespace Tripolygon.UModelerX.UModelerClassic
{
	[Serializable]
	public class UVParameter
	{
		[SerializeField]
		public Vector2 shift;

		[SerializeField]
		public Vector2 scale;

		[SerializeField]
		public float rotation;
	}
}
