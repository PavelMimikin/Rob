namespace Tripolygon.UModelerX.Runtime
{
	public static class TexturePaintParametricLayerStrategyRegistry
	{
		private static readonly ITexturePaintParametricLayerStrategy TextStrategy;

		private static readonly ITexturePaintParametricLayerStrategy ShapeStrategy;

		public static ITexturePaintParametricLayerStrategy Get(TexturePaintLayer layer)
		{
			return null;
		}
	}
}
