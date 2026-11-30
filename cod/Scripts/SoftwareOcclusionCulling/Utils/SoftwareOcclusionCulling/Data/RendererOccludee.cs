using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

namespace Utils.SoftwareOcclusionCulling.Data
{
	[Serializable]
	public class RendererOccludee
	{
		public Renderer[] Renderers;

		public ShadowCastingMode[] DefaultRendererShadowsMode;

		[NonSerialized]
		private bool _rendererStateInitialized;

		[NonSerialized]
		private bool _isVisible;

		[NonSerialized]
		private bool _isShadowVisible;

		public RendererOccludee(List<Renderer> renderers)
		{
		}

		public void SetCorrectRendererState(bool isVisible, bool isVisibleShadow)
		{
		}

		private static ShadowCastingMode GetShadowsMode(bool isVisible, bool isVisibleShadow, ShadowCastingMode defaultShadowsMode)
		{
			return (ShadowCastingMode)0;
		}

		public void ResetVisibility()
		{
		}
	}
}
