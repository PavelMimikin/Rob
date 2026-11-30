using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

namespace Utils.Wires
{
	public class WireAnimationController : IDisposable
	{
		private readonly WireAnimationSettings _settings;

		private readonly List<MeshRenderer> _meshRenderers;

		private readonly Material _materialInstance;

		private MaterialPropertyBlock _propertyBlock;

		public WireAnimationController(Material material, WireAnimationSettings settings, List<MeshRenderer> meshRenderers)
		{
		}

		public void Dispose()
		{
		}

		public void ManualUpdate()
		{
		}

		private void BeginCameraRender(ScriptableRenderContext context, Camera currentCamera)
		{
		}
	}
}
