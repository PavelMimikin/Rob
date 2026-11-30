using System;
using UnityEngine;

namespace Tripolygon.UModelerX.Runtime
{
	[Serializable]
	public class TexturePaintFillPayload
	{
		public Vector2 tiling;

		public Vector2 offset;

		public float rotation;

		public TexturePaintFillPayload Clone()
		{
			return null;
		}
	}
}
