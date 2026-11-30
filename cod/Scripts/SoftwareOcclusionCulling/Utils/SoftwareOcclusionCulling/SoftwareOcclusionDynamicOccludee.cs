using System.Diagnostics;
using UnityEngine;
using Utils.Geometry;
using Utils.LightProbesManager;
using Utils.SoftwareOcclusionCulling.Data;

namespace Utils.SoftwareOcclusionCulling
{
	public class SoftwareOcclusionDynamicOccludee : MonoBehaviour
	{
		[SerializeField]
		private MonoBehaviour _rendererProvider;

		private RendererOccludee _rendererOccludee;

		private bool _initialized;

		[field: SerializeField]
		public OrientedBoundingBoxData OrientedBoundingBoxData { get; private set; }

		public bool IsVisible { get; private set; }

		public bool IsShadowVisible { get; private set; }

		[Conditional("SOFTWARE_OCCLUSION")]
		private void OnEnable()
		{
		}

		private void Initialize(ISharedRendererProvider provider)
		{
		}

		[Conditional("SOFTWARE_OCCLUSION")]
		private void OnDisable()
		{
		}

		internal void SetVisibility(bool isVisible)
		{
		}

		internal void SetShadowVisibility(bool isVisible)
		{
		}

		internal void ApplyRendererState()
		{
		}

		internal void ResetVisibility()
		{
		}
	}
}
