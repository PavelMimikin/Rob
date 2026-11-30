using Core.Updater;
using Game.Locations;
using UnityEngine;
using Utils.MinimapRenderer;

namespace Game.Battle
{
	public class MinimapRendererFeatureUpdater : IUpdater
	{
		private readonly MinimapRenderersModel _minimapRenderersModel;

		public MinimapRendererFeatureUpdater(MinimapRenderersModel minimapRenderersModel, MapMeshView mapMeshView, RenderTexture renderTextureMinimap, Rect minimapBorderRect)
		{
		}

		public void Update()
		{
		}
	}
}
