using System.Collections.Generic;
using Unity.Collections;
using UnityEngine;
using Utils.Builder.Content.Grass.Scripts.Data;
using Utils.Geometry;
using Utils.Grass.Scripts.Data;
using Utils.Grass.Scripts.Editor;
using Utils.InstancedRendering;

namespace Utils.Grass.Scripts
{
	[ExecuteInEditMode]
	public class GrassRenderer : MonoBehaviour
	{
		private static readonly int _grassOnTerrainTexture;

		private static readonly int _grassOnTerrainTextureParams2;

		public static readonly int GrassOnTerrainTextureParams;

		public const uint LightLayerGrass = 4u;

		[SerializeField]
		private bool _drawGizmos;

		[SerializeField]
		private bool _debugLods;

		private InstancedRendererBase _instancedRenderer;

		private PrototypesSettingsViewDescriptions _prototypesSettingsViewDescriptions;

		private bool _tryUseRendererIndirect;

		private bool _isLodCrossFadeEnabled;

		private bool _isShadowsEnabled;

		private bool _isDebugLodsEnabled;

		private float _visibleDistanceFactor;

		private float _distanceForLodCalculations;

		private bool _isRendered;

		private INativeDisposable[] _rendererDisposableDataPerPrototype;

		private List<PrototypeViewDescription> _prototypes;

		private GrassData _grassData;

		private List<OrientedBoundingRect> _dynamicCullingRects;

		[field: SerializeField]
		[field: Range(0f, 1f)]
		public float VisibleDistanceFactor { get; set; }

		public int GrassCount { get; private set; }

		public void Initialize(List<PrototypeViewDescription> prototypes, GrassData grassData, PrototypesSettingsViewDescriptions prototypesSettingsViewDescriptions, bool tryUseRendererIndirect, List<OrientedBoundingRect> dynamicCullingRects = null)
		{
		}

		public void ManualUpdate(GrassQualityPreset grassQualityPreset, Light mainLight, bool isShadowsEnabled, float shadowsDistance)
		{
		}

		private bool PrototypeDistancesAreSame()
		{
			return false;
		}

		private void CreateInstancedRenderer()
		{
		}

		public void Clear()
		{
		}

		private void LateUpdate()
		{
		}

		private void OnDrawGizmosSelected()
		{
		}

		[ContextMenu("ReInitializeRenderer")]
		public void ReInitializeRenderer()
		{
		}

		public Material[] GetMaterials()
		{
			return null;
		}
	}
}
