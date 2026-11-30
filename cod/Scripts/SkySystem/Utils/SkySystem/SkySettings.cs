using UnityEngine;
using UnityEngine.Rendering;

namespace Utils.SkySystem
{
	[CreateAssetMenu(fileName = "SkySettings", menuName = "ScriptableObjects/Sky/Settings")]
	public class SkySettings : ScriptableObject
	{
		public const float MaxSkyboxSunScale = 50f;

		[Header("Небо")]
		public bool EnableSkybox;

		public Material SkyboxMaterial;

		public bool EnableDynamicSkybox;

		public float WindSpeed;

		[Range(0f, 360f)]
		public float WindDirection;

		[Range(0f, 360f)]
		public float SkyboxRotation;

		[Range(0f, 1f)]
		public float SkyboxScrollDistance;

		public Texture SkyboxTexture;

		[ColorUsage(true, true)]
		public Color SkyboxColor;

		public Color SkyboxLowerHemisphereColor;

		[Space]
		public Texture2D SkyboxSunTexture;

		[ColorUsage(false, true)]
		public Color SkyboxSunColor;

		[Range(0f, 50f)]
		public float SkyboxSunScale;

		public bool EnableAdditionalGlowAroundSun;

		[Range(0f, 1f)]
		public float SkyboxSunGlowSize;

		public Gradient SunGlowColorGradient;

		[Range(0f, 5f)]
		public float SkyboxSunGlowIntensity;

		[Header("Облака от главного света")]
		public bool EnableMainLightCookie;

		public Texture2D MainLightCookie;

		public Vector2 MainLightCookieScale;

		public float MainLightCookieSpeedCoeff;

		[Header("Освещение")]
		public AmbientMode AmbientMode;

		[ColorUsage(false, true)]
		public Color AmbientGroundColor;

		[ColorUsage(false, true)]
		public Color AmbientEquatorColor;

		[ColorUsage(false, true)]
		public Color AmbientSkyColor;

		public SphericalHarmonicsL2 BaseAmbientProbeForCustomMode;

		[Range(0f, 2f)]
		public float AmbientIntensity;

		[Header("Запеченое освещение")]
		public AmbientMode BakedAmbientMode;

		[ColorUsage(false, true)]
		public Color BakedAmbientGroundColor;

		[ColorUsage(false, true)]
		public Color BakedAmbientEquatorColor;

		[ColorUsage(false, true)]
		public Color BakedAmbientSkyColor;

		public SphericalHarmonicsL2 BakedBaseAmbientProbeForCustomMode;

		[Range(0f, 2f)]
		public float BakedAmbientIntensity;

		[Header("Отражения")]
		public bool EnableReflections;

		public Cubemap ReflectionCubemap;

		[Range(0f, 1f)]
		public float ReflectionIntensityMultiplier;

		public Cubemap VehicleReflectionCubemap;

		[Range(0f, 1f)]
		public float VehicleReflectionIntensityMultiplier;

		[Header("Дополнительный свет для персонажа")]
		public Vector4 CharacterSecondLightDirection;

		public float CharacterSecondLightIntensity;

		public Color CharacterSecondLightColor;

		[Header("Туман")]
		public bool EnableFog;

		public int FogLayer;

		public float FogHorizon;

		public Material FogMaterial;

		public Color FogColor;

		public Color FogColorObjects;

		public Color FogColorNearSun;

		public Color FogColorNearSunObjects;

		public bool OverrideFogSkyboxSunDirection;

		public Vector3 OverridingFogSkyboxSunAngle;

		[Range(0f, 1f)]
		public float FogNearSunFactor;

		[Range(0.0001f, 1f)]
		public float FogNearSunFactorBlend;

		public Texture FogSkyboxTexture;

		[Range(0f, 10f)]
		public float FogSkyboxTextureMinMip;

		[Range(0f, 20f)]
		public float FogSkyboxTextureMipMapSelectionBias;

		public bool FogOverrideSkyboxRotation;

		public float FogSkyboxRotation;

		[Range(0f, 1f)]
		public float FogSkyBlend;

		[Header("Туман Слой 1(Используйте как слабенький туман который\nначинается на небольшом удалении от игрока)")]
		[Tooltip("Толщина тумана")]
		[Range(0f, 1f)]
		public float FogDensity1;

		[Tooltip("Изменение толщины туманы от высоты(чем меньше значение тем медленнее туман уменьшается и соответственно тем он шире по высоте")]
		[Range(0.001f, 0.1f)]
		public float FogHeightFalloff1;

		[Tooltip("Изменение реальной высоты объектов(чем больше значение - тем гуще туман)")]
		public float FogHeightOffset1;

		[Tooltip("Расстояние от камеры на котором начинается расчет плотности тумана")]
		[Range(0f, 2000f)]
		public float FogStartDistance1;

		[Tooltip("Максимальная непрозрачность слоя тумана")]
		[Range(0f, 1f)]
		public float FogMaxOpacity1;

		[Header("Туман Слой два(Используйте с большей StartDistance чем\nу первого слоя для создания густого тумана в дали)")]
		public bool EnableSecondFogLayer;

		[Range(0f, 1f)]
		public float FogDensity2;

		[Range(0.001f, 0.1f)]
		public float FogHeightFalloff2;

		public float FogHeightOffset2;

		[Range(0f, 2000f)]
		public float FogStartDistance2;

		[Range(0f, 1f)]
		public float FogMaxOpacity2;

		[Header("Изменение параметров тумана от позиции камеры по Y")]
		public bool ChangeFogSettingsWithCameraPositionY;

		[Header("Туман Слой 1")]
		[Range(0f, 1f)]
		public float HighFogDensity1;

		[Range(0.001f, 0.1f)]
		public float HighFogHeightFalloff1;

		public float HighFogHeightOffset1;

		[Range(0f, 2000f)]
		public float HighFogStartDistance1;

		[Header("Туман Слой 2")]
		[Range(0f, 1f)]
		public float HighFogDensity2;

		[Range(0.001f, 0.1f)]
		public float HighFogHeightFalloff2;

		public float HighFogHeightOffset2;

		[Range(0f, 2000f)]
		public float HighFogStartDistance2;

		[Tooltip("Позиция Y камеры когда используются обычные настройки тумана, они постепенно меняются к настройкам High тумана, с высотой камеры")]
		public float TransitionToHighFogStartY;

		[Tooltip("Позиция Y камеры когда используются только High настройки тумана")]
		public float TransitionToHighFogEndY;

		[Header("Дальний туман(для маскировки границы вода/небо)")]
		public bool EnableFarFog;

		[Tooltip("Минимальное расстояние от камеры - дальний туман начинает появляться")]
		public float FarFogDistanceStart;

		[Tooltip("Максимальное расстояние от камеры - дальний туман становится полностью не прозрачным")]
		public float FarFogDistanceEnd;

		[Tooltip("Дальний туман плавно уменьшается по высоте(Start - полностью не прозрачный туман, End - полностью прозрачный)")]
		public float FarFogVerticalStart;

		public float FarFogVerticalEnd;

		[Tooltip("Настройки плавного уменьшения дальнего тумана по высоте(когда камера высоко)")]
		public float FarFogHighVerticalStart;

		public float FarFogHighVerticalEnd;

		[Tooltip("Позиция Y камеры когда используются обычные настройки дальнего тумана, они постепенно меняются к настройкам High тумана, с высотой камеры")]
		public float FarFogTransitionToHighSettingsStartY;

		[Tooltip("Позиция Y камеры когда используются только High настройки дальнего тумана")]
		public float FarFogTransitionToHighSettingsEndY;
	}
}
