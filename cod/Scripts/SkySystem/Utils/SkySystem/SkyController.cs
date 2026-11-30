using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

namespace Utils.SkySystem
{
	[ExecuteInEditMode]
	public class SkyController : MonoBehaviour
	{
		private static readonly int _customMainLightWorldToLight;

		private static readonly Matrix4x4 _directionalLightProjection;

		[SerializeField]
		public SkySettings Settings;

		[SerializeField]
		public Transform LightTransform;

		[SerializeField]
		public Light MainLight;

		[SerializeField]
		public bool EnableFogInEditor;

		[SerializeField]
		public Light[] AdditionalLights;

		private UniversalAdditionalLightData _mainLightUniversalAdditionalLightData;

		private Camera _camera;

		private AmbientMode _previousAmbientMode;

		private float _scrollFactor;

		private Texture2D _sunGlowGradientTexture;

		private bool _lightBakingInProcess;

		public bool LightBakingInProcess
		{
			get
			{
				return false;
			}
			set
			{
			}
		}

		public void Update()
		{
		}

		public void SetMainLightActive(bool isActive)
		{
		}

		private void UpdateMainLightCookie()
		{
		}

		private void GetLightUVScaleOffset(UniversalAdditionalLightData additionalLightData, out Matrix4x4 uvScaleMatrix, out Matrix4x4 uvOffsetMatrix)
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0008: Unknown result type (might be due to invalid IL or missing references)
			uvScaleMatrix = default(Matrix4x4);
			uvOffsetMatrix = default(Matrix4x4);
		}

		private void UpdateCharacterSecondLight()
		{
		}

		public void UpdateSunGlowGradientTexture()
		{
		}

		private void UpdateSkybox()
		{
		}

		private void UpdateFog()
		{
		}

		private void SetBakedAmbientLight()
		{
		}

		private void UpdateAmbientLight()
		{
		}

		private void UpdateReflections()
		{
		}

		private float RayOriginTerm(float density, float heightFalloff, float heightOffset, Camera cam)
		{
			return 0f;
		}

		private void OnDisable()
		{
		}
	}
}
