using Tripolygon.UModeler.Models;
using UnityEngine;

namespace Tripolygon.UModelerX.Runtime
{
	public sealed class TexturePaintFillLayerEditorAdapter : TexturePaintLayerEditorAdapter
	{
		[UMProperty(Category = "Fill")]
		public Vector2 Tiling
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

		[UMProperty(Category = "Fill")]
		public Vector2 Offset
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

		[UMProperty(Category = "Fill")]
		public float Rotation
		{
			get
			{
				return 0f;
			}
			set
			{
			}
		}

		public TexturePaintFillLayerEditorAdapter(TexturePaintLayer layer)
			: base(null)
		{
		}
	}
}
