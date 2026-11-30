using System.Collections.Generic;
using UnityEngine;
using Utils.Builder.Content.Water.Scripts.Data;
using Utils.Builder.Content.Water.Scripts.FFT;
using Utils.Builder.Content.Water.Scripts.FFT.RendererFeature;
using Utils.Builder.Content.Water.Scripts.QuadTree;
using Utils.Builder.Content.Water.Scripts.TopDownTextures;

namespace Utils.Builder.Content.Water.Scripts
{
	[ExecuteInEditMode]
	public class WaterController : MonoBehaviour
	{
		[SerializeField]
		private WaterSettings _settings;

		[SerializeField]
		private int _wavesCount;

		[SerializeField]
		private Vector4[] _wavesData;

		[SerializeField]
		private Material _material;

		[SerializeField]
		private Material _materialLod;

		[SerializeField]
		private Material _materialMinimalWaterQuality;

		[SerializeField]
		private Material _materialMinimalWaterQualityLod;

		[SerializeField]
		private WaterQuadTreeSettings _quadTreeSettings;

		[SerializeField]
		private WaterQuadTreeMeshes _meshes;

		[SerializeField]
		private WaterQuadTreeData _quadTreeData;

		[SerializeField]
		private WaterTopDownTexturesData _waterTopDownTexturesData;

		[SerializeField]
		private WaterFFTModuleSettings _waterFFTModuleSettings;

		private Texture2D _rampTexture0;

		private Texture2D _rampTexture1;

		private WaterQualityPreset? _waterQualityPreset;

		private WaterQuadTreeRenderer _renderer;

		private readonly List<WaterFFTRendererFeature> _waterFFTRendererFeatureList;

		private int _currentResolutionWaterFFT;

		private int _currentCascadesNumberWaterFFT;

		private int _currentAnisoLevelWaterFFT;

		private bool _waterFFTInitialized;

		private bool _depthNormalTextureIsAvailable;

		public WaterQuadTreeSettings QuadTreeSettings
		{
			get
			{
				return null;
			}
		}

		public WaterTopDownTexturesData WaterTopDownTexturesData
		{
			get
			{
				return null;
			}
		}

		public void SetMeshes(WaterQuadTreeMeshes meshes)
		{
		}

		public void SetQuadTreeData(WaterQuadTreeData quadTreeData)
		{
		}

		public void SetTopDownTextures(WaterTopDownTexturesData waterTopDownTexturesData)
		{
		}

		public void ManualUpdate(WaterQuadTreeQualitySettings quadTreeQualitySettings, WaterQualityPreset waterQualityPreset, bool depthNormalTextureIsAvailable)
		{
		}

		private bool NeedReInitializeWaterFFT(WaterFFTModuleSettings waterFFTModuleSettings)
		{
			return false;
		}

		private void LateUpdate()
		{
		}

		private void UpdateSettings(WaterQualityPreset waterQualityPreset)
		{
		}

		public void ReInitialize()
		{
		}

		private void OnDisable()
		{
		}

		private void DisposeRenderer()
		{
		}

		private void SetWaterShaderUniforms()
		{
		}

		private void ChangeWaterQuality(string keywordToEnable)
		{
		}

		private void SetupWaves()
		{
		}

		private void GenerateColorRamp0()
		{
		}

		private void GenerateColorRamp1()
		{
		}
	}
}
