using System.Collections.Generic;
using Core.Updater;
using UnityEngine;

namespace Game.Global.UI
{
	public class UiCanvasRenderModeUpdater : IUpdater
	{
		private readonly UiCameraCanvasView _uiCameraCanvasView;

		private readonly IReadOnlyList<GameObject> _roots;

		private RenderMode _renderMode;

		public UiCanvasRenderModeUpdater(UiCameraCanvasView uiCameraCanvasView, IReadOnlyList<GameObject> roots)
		{
		}

		public void Update()
		{
		}
	}
}
