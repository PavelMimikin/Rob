using UnityEngine;

namespace Tripolygon.UModelerX.Runtime
{
	public interface ITexturePaintParametricLayerStrategy
	{
		void RenderContent(TexturePaintLayer layer, RenderTexture target);

		Vector2[] GetBaseQuad(TexturePaintLayer layer);
	}
}
