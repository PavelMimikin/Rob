using System;
using UnityEngine;

namespace Tripolygon.UModelerX.Runtime
{
	[Serializable]
	public class TexturePaintParametricTransformPayload
	{
		public Matrix4x4 contentToWorld;

		public Vector2[] quadCorners;

		public string channel;

		public TexturePaintParametricTransformPayload Clone()
		{
			return null;
		}
	}
}
