using UnityEngine;

namespace Tripolygon.UModelerX.Runtime
{
	internal sealed class TexturePaintTextParametricLayerStrategy : ITexturePaintParametricLayerStrategy
	{
		public void RenderContent(TexturePaintLayer layer, RenderTexture target)
		{
		}

		public Vector2[] GetBaseQuad(TexturePaintLayer layer)
		{
			return null;
		}

		private static FontStyle GetFontStyle(TexturePaintLayer layer)
		{
			return (FontStyle)0;
		}

		private static Font LoadFont(string fontIdentifier)
		{
			return null;
		}
	}
}
