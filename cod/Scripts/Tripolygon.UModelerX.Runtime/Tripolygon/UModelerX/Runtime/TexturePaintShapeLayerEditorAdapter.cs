using UnityEngine;

namespace Tripolygon.UModelerX.Runtime
{
	public sealed class TexturePaintShapeLayerEditorAdapter : TexturePaintLayerEditorAdapter
	{
		public TexturePaintLayer.ParametricShapeKind ShapeKind
		{
			get
			{
				return TexturePaintLayer.ParametricShapeKind.Rectangle;
			}
			set
			{
			}
		}

		public Vector2 ShapeAnchor
		{
			get
			{
				//IL_0002: Unknown result type (might be due to invalid IL or missing references)
				//IL_0008: Unknown result type (might be due to invalid IL or missing references)
				return default(Vector2);
			}
			set
			{
			}
		}

		public Vector2 ShapeCurrent
		{
			get
			{
				//IL_0002: Unknown result type (might be due to invalid IL or missing references)
				//IL_0008: Unknown result type (might be due to invalid IL or missing references)
				return default(Vector2);
			}
			set
			{
			}
		}

		public float ShapeStrokeWidth
		{
			get
			{
				return 0f;
			}
			set
			{
			}
		}

		public Color ShapeStrokeColor
		{
			get
			{
				//IL_0002: Unknown result type (might be due to invalid IL or missing references)
				//IL_0008: Unknown result type (might be due to invalid IL or missing references)
				return default(Color);
			}
			set
			{
			}
		}

		public Color ShapeFillColor
		{
			get
			{
				//IL_0002: Unknown result type (might be due to invalid IL or missing references)
				//IL_0008: Unknown result type (might be due to invalid IL or missing references)
				return default(Color);
			}
			set
			{
			}
		}

		public int ShapeStrokeStyle
		{
			get
			{
				return 0;
			}
			set
			{
			}
		}

		public float ShapeCornerRadius
		{
			get
			{
				return 0f;
			}
			set
			{
			}
		}

		public int ShapeLineCap
		{
			get
			{
				return 0;
			}
			set
			{
			}
		}

		public TexturePaintShapeLayerEditorAdapter(TexturePaintLayer layer)
			: base(null)
		{
		}
	}
}
