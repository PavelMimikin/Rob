using System.Collections.Generic;
using UnityEngine;

namespace Utils.RenderersCullingSystem
{
	public class RenderersVisibility
	{
		private readonly List<Renderer> _renderers;

		private readonly List<int> _hideMasks;

		private readonly Dictionary<Renderer, int> _indices;

		public int Register(Renderer renderer)
		{
			return 0;
		}

		public void Hide(int index, RenderersHideReason reason)
		{
		}

		public void Show(int index, RenderersHideReason reason)
		{
		}

		public void Reset(RenderersHideReason reason)
		{
		}

		private void SetForceRenderingOff(int index, bool forceRenderingOff)
		{
		}
	}
}
