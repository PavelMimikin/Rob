namespace ShinySSRR
{
	public static class ShaderParams
	{
		public static int MainTex;

		public static int NoiseTex;

		public static int BumpMap;

		public static int BumpMap_ST;

		public static int BumpMap_Scale;

		public static int BaseMap_ST;

		public static int OcclusionMap;

		public static int OcclusionStrength;

		public static int MetallicGradientTex;

		public static int SmoothnessGradientTex;

		public static int SkyboxCubemap;

		public static int CameraDepthTexture;

		public static int CameraNormalsTexture;

		public static int MotionVectorTexture;

		public static int CameraGBuffer0;

		public static int CameraGBuffer1;

		public static int CameraGBuffer2;

		public static int Color;

		public static int BaseColor;

		public static int Smoothness;

		public static int Reflectivity;

		public static int SmoothnessMap;

		public static int MetallicGlossMap;

		public static int MaterialData;

		public static int DistortionData;

		public static int SSRSettings;

		public static int SSRSettings2;

		public static int SSRSettings3;

		public static int SSRSettings4;

		public static int SSRSettings5;

		public static int SSRSettings6;

		public static int SSRSettings7;

		public static int SSRRayCastDataPacked;

		public static int SSRBlurStrength;

		public static int EdgeAwareEnabled;

		public static int WorldToViewDir;

		public static int ViewToWorldDir;

		public static int CameraViewDir;

		public static int MinimumBlur;

		public static int StencilValue;

		public static int StencilCompareFunction;

		public static int TemporalResponseSpeed;

		public static int MinimumThickness;

		public static int BoundsMin;

		public static int BoundsSize;

		public static int DarkReflectionsIntensity;

		public static int DebugDepthMultiplier;

		public static int MaxBrightness;

		public static int ColorTex;

		public static int RayCast;

		public static int BlurRT;

		public static int ReflectionsTex;

		public static int ReflectionsOpaqueTex;

		public static int NaNBuffer;

		public static int PrevResolveNameId;

		public static int TempAcum;

		public static int DownscaledDepthRT;

		public const string DownscaledBackDepthTextureName = "_DownscaledShinyBackDepthRT";

		public static int DownscaledBackDepthRT;

		public const string SKW_JITTER = "SSR_JITTER";

		public const string SKW_NORMALMAP = "SSR_NORMALMAP";

		public const string SKW_SCREEN_SPACE_NORMALS = "SSR_SCREEN_SPACE_NORMALS";

		public const string SKW_OCCLUSIONMAP = "SSR_OCCLUSIONMAP";

		public const string SKW_DENOISE = "SSR_DENOISE";

		public const string SKW_SMOOTHNESSMAP = "SSR_SMOOTHNESSMAP";

		public const string SKW_REFINE_THICKNESS = "SSR_THICKNESS_FINE";

		public const string SKW_BACK_FACES = "SSR_BACK_FACES";

		public const string SKW_CUSTOM_SMOOTHNESS_METALLIC_PASS = "SSR_CUSTOM_SMOOTHNESS_METALLIC_PASS";

		public const string SKW_SKYBOX = "SSR_SKYBOX";

		public const string SKW_SKYBOX_VISIBLE_ONLY = "SSR_SKYBOX_VISIBLE_ONLY";

		public const string SKW_LIMIT_BOUNDS = "SSR_LIMIT_BOUNDS";

		public const string SKW_DARK_REFLECTIONS = "SSR_DARK_REFLECTIONS";

		public const string SKW_METALLIC_BOOST = "SSR_METALLIC_BOOST";

		public const string SKW_BLEND_REFLECTIONS = "SSR_BLEND_REFLECTIONS";

		public const string SKW_ORTHO_SUPPORT = "SSR_ORTHO_SUPPORT";

		public const string SKW_VIGNETTE_RADIAL = "SSR_VIGNETTE_RADIAL";
	}
}
