using System;
using UnityEngine;

namespace Tripolygon.UModelerX.Runtime
{
	[Serializable]
	public class TexturePaintShapePayload
	{
		public TexturePaintLayer.ParametricShapeKind shapeKind;

		public Vector2 shapeAnchor;

		public Vector2 shapeCurrent;

		public float shapeStrokeWidth;

		public Color shapeStrokeColor;

		public Color shapeFillColor;

		public int shapeStrokeStyle;

		public float shapeCornerRadius;

		public int shapeLineCap;

		public TexturePaintShapePayload Clone()
		{
			return null;
		}
	}
}
