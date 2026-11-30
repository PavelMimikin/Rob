using System;
using UnityEngine;
using UnityEngine.Rendering;
using Utils.ShinySSRR.Runtime.Extension;

namespace ShinySSRR
{
	[ExecuteInEditMode]
	[VolumeComponentMenu("Kronnect/Shiny SSR")]
	public class ShinyScreenSpaceRaytracedReflections : VolumeComponent, IPostProcessComponent
	{
		[Serializable]
		public sealed class ReflectionStyleParameter : VolumeParameter<ReflectionStyle>
		{
		}

		[Serializable]
		public sealed class ReflectionsWorkflowParameter : VolumeParameter<ReflectionsWorkflow>
		{
		}

		[Serializable]
		public sealed class DebugViewParameter : VolumeParameter<DebugView>
		{
		}

		[Serializable]
		public sealed class SkyboxReflectionModeParameter : VolumeParameter<SkyboxReflectionMode>
		{
		}

		[Serializable]
		public sealed class SkyboxResolutionParameter : VolumeParameter<SkyboxResolution>
		{
		}

		[Serializable]
		public sealed class SkyboxUpdateModeParameter : VolumeParameter<SkyboxUpdateMode>
		{
		}

		[Serializable]
		public sealed class SkyboxContributionPassParameter : VolumeParameter<SkyboxContributionPass>
		{
		}

		[Serializable]
		public sealed class VignetteModeParameter : VolumeParameter<VignetteMode>
		{
		}

		[Serializable]
		public sealed class DepthPrecisionParameter : VolumeParameter<DepthPrecision>
		{
		}

		[Serializable]
		public sealed class CompareFunctionParameter : VolumeParameter<CompareFunction>
		{
		}

		public ReflectionStyleParameter reflectionStyle;

		[Tooltip("Reflection multiplier")]
		public ClampedFloatParameter reflectionsMultiplier;

		[Tooltip("Show reflections in SceneView window")]
		public BoolParameter showInSceneView;

		[Tooltip("The 'Smoothness Only' workflow only takes into account a single value for both reflections intensity and roughness. The 'Metallic And Smoothness' workflow uses full physically based material properties where the metallic property defines the intensity of the reflection and the smoothness property its roughness.")]
		public ReflectionsWorkflowParameter reflectionsWorkflow;

		[Tooltip("Max number of samples used during the raymarch loop")]
		public ClampedIntParameter sampleCount;

		[Tooltip("Maximum reflection distance")]
		public FloatParameter maxRayLength;

		[Tooltip("Assumed thickness of geometry in the depth buffer before binary search")]
		public FloatParameter thickness;

		[Tooltip("Number of refinements steps when a reflection hit is found")]
		public ClampedIntParameter binarySearchIterations;

		[Tooltip("Increase accuracy of reflection hit after binary search by discarding points farther than a reduced thickness.")]
		public BoolParameter refineThickness;

		[Tooltip("Assumed thickness of geometry in the depth buffer after binary search")]
		public ClampedFloatParameter thicknessFine;

		[Tooltip("Jitter helps smoothing edges")]
		public ClampedFloatParameter jitter;

		[Tooltip("Animates jitter every frame")]
		public BoolParameter animatedJitter;

		[Tooltip("Performs a depth pre-pass to compute true thickness instead of assuming a fixed thickness for all geometry. This option can be expensive since it requires drawing the back depth of all opaque objects in the view frustum. You may need to increase the sample count as well.")]
		public BoolParameter computeBackFaces;

		[Tooltip("Minimum allowed thickness for any geometry.")]
		public ClampedFloatParameter thicknessMinimum;

		[Tooltip("Which objects should be included in the back-faces depth pass.")]
		public LayerMaskParameter computeBackFacesLayerMask;

		[Tooltip("Downsampling multiplier applied to the final blurred reflections")]
		public ClampedIntParameter downsampling;

		[Tooltip("Bias applied to depth checking. Increase if reflections desappear at the distance")]
		public FloatParameter depthBias;

		[Tooltip("Enables temporal filter which reduces flickering")]
		public BoolParameter temporalFilter;

		[Tooltip("Temporal filter response speed determines how fast the history buffer is discarded")]
		public FloatParameter temporalFilterResponseSpeed;

		[Tooltip("Minimum smoothness to receive reflections")]
		public ClampedFloatParameter smoothnessThreshold;

		[Tooltip("Reflection min intensity")]
		public ClampedFloatParameter reflectionsMinIntensity;

		[Tooltip("Reflection max intensity")]
		public ClampedFloatParameter reflectionsMaxIntensity;

		[Tooltip("Clamps HDR reflection values to prevent overly bright spots.")]
		public ClampedFloatParameter hdrClamp;

		[Tooltip("Reflection intensity mapping curve.")]
		public AnimationCurveParameter reflectionsIntensityCurve;

		[Tooltip("Reflection smooothness mapping curve.")]
		public AnimationCurveParameter reflectionsSmoothnessCurve;

		[Tooltip("Reduces reflection based on view angle")]
		public ClampedFloatParameter fresnel;

		[Tooltip("Reflection decay with distance to reflective point")]
		public FloatParameter decay;

		[Tooltip("Improves appearance of metallic surfaces in deferred.")]
		public ClampedFloatParameter metallicBoost;

		[Tooltip("Metallic threshold.")]
		public ClampedFloatParameter metallicBoostThreshold;

		[Tooltip("Reduces intensity of specular reflections")]
		public BoolParameter specularControl;

		[Min(0f)]
		[Tooltip("Power of the specular filter")]
		public FloatParameter specularSoftenPower;

		[Tooltip("Controls how skybox reflections are rendered. 'Disabled' turns off skybox reflections. 'Visible Sky Only' reflects the skybox only when sky is visible on screen at the ray endpoint. '3D Cubemap' uses a captured cubemap for fallback reflections.")]
		public SkyboxReflectionModeParameter skyboxReflectionMode;

		[Tooltip("Skybox reflection intensity. Use only if you wish the sky or camera background to be reflected on the surfaces.")]
		public ClampedFloatParameter skyboxIntensity;

		[Tooltip("Resolution of the skybox snapshot cubemap. Usual values are 1024 or 2048.")]
		public SkyboxResolutionParameter skyboxResolution;

		[Tooltip("How often the skybox should be baked")]
		public SkyboxUpdateModeParameter skyboxUpdateMode;

		[Tooltip("Time in seconds between each skybox snapshot. 0 = continuous.")]
		public FloatParameter skyboxUpdateInterval;

		[Tooltip("Specify if skybox contribution should be added to deferred reflections, forward reflections (objects with reflections scripts) or both. Note that in deferred, skybox contribution could be visible through transparent objects so you may also want to uncomment the [ImageEffectOpaque] line in ShinySSRR.cs to ensure reflections are rendered before transparent objects.")]
		public SkyboxContributionPassParameter skyboxContributionPass;

		[Tooltip("User defined cubemap for skybox reflections")]
		public TextureParameter skyboxCustomCubemap;

		[Tooltip("If enabled, the skybox cubemap will be created with DefaultHDR color format")]
		public BoolParameter skyboxHDR;

		[Tooltip("Culling Mask used while baking the skybox cubemap. 0 captures only the default skybox set in Render Settings")]
		public LayerMaskParameter skyboxCullingMask;

		[Tooltip("Attenuates reflections near camera (attenuation start in meters)")]
		public FloatParameter nearCameraAttenuationStart;

		[Tooltip("Attenuates reflections near camera (range in meter)")]
		public FloatParameter nearCameraAttenuationRange;

		[Tooltip("Attenuates reflections far from camera (distance in meters)")]
		public FloatParameter farCameraAttenuationStart;

		[Tooltip("Attenuates reflections far from camera (range in meters)")]
		public FloatParameter farCameraAttenuationRange;

		[Tooltip("Specify a volume where reflections can be rendered.")]
		public BoolParameter useCustomBounds;

		public Vector3Parameter boundsMin;

		public Vector3Parameter boundsMax;

		[Tooltip("Controls the attenuation range of effect on screen borders")]
		public ClampedFloatParameter vignetteSize;

		[Tooltip("Controls the attenuation gradient of effect on screen borders")]
		public ClampedFloatParameter vignettePower;

		[Tooltip("Vignette falloff shape: Edge uses max distance to edges, Radial uses distance from center.")]
		public VignetteModeParameter vignetteMode;

		[Tooltip("Ray dispersion with distance")]
		public FloatParameter fuzzyness;

		[Tooltip("Makes sharpen reflections near objects")]
		public FloatParameter contactHardening;

		[Tooltip("Minimum blur to be applied")]
		public ClampedFloatParameter minimumBlur;

		[Tooltip("Downsampling multiplier applied to the blur")]
		public ClampedIntParameter blurDownsampling;

		[Tooltip("Custom directional blur strength")]
		public Vector2Parameter blurStrength;

		[Tooltip("Reduce blur across geometry edges (edge-aware weighting)")]
		public BoolParameter edgeAwareBlur;

		[Tooltip("Show final result / debug view or compare view")]
		public DebugViewParameter debugView;

		[Tooltip("Depth multiplier for debug view")]
		public MinFloatParameter debugDepthMultiplier;

		[Tooltip("Depth precision of the downscaled depth buffer. Full precision provides better accuracy but uses more memory.")]
		public DepthPrecisionParameter depthPrecision;

		[Tooltip("Position of the dividing line")]
		public ClampedFloatParameter separationPos;

		[Tooltip("HDR reflections")]
		public BoolParameter lowPrecision;

		[Tooltip("Prevents out of range colors when composing reflections in the destination buffer. This operation performs a ping-pong copy of the frame buffer which can be expensive. Use only if required.")]
		public BoolParameter stopNaN;

		[Tooltip("Enables stencil check during GI composition. This option let you exclude GI over certain objects that also use stencil buffer.")]
		public BoolParameter stencilCheck;

		public IntParameter stencilValue;

		public CompareFunctionParameter stencilCompareFunction;

		[Tooltip("Uses any reflection script when rendering in deferred rendering path. Usually, when rendering in deferred, you don't need to add Reflections scripts to gameobjects to get reflections. However, some effects can be achieved on transparent objects like puddles by adding a Reflections script on them.")]
		public BoolParameter useReflectionsScripts;

		[Tooltip("Which reflections scripts can be used when in deferred.")]
		public LayerMaskParameter reflectionsScriptsLayerMask;

		[Tooltip("In deferred, skips full screen deferred pass. This way you can just compute reflections on surfaces with Reflections scripts.")]
		public BoolParameter skipDeferredPass;

		[Tooltip("In deferred and when also using reflections script, improve reflections blending. This option can be useful to combine opaque reflections with reflections over transparent objects.")]
		public ClampedFloatParameter opaqueReflectionsBlending;

		[Tooltip("Enables support for transparent objects which will also be reflected. Choose by layers or add a Shiny Transparent Support script to the desired transparent objects.")]
		public BoolParameter transparencySupport;

		[Tooltip("Which layers are considered transparent.")]
		public LayerMaskParameter transparentLayerMask;

		public ShinyScreenSpaceRaytracedReflectionsExtension ShinyScreenSpaceRaytracedReflectionsExtension;

		public static float metallicGradientCachedId;

		public static float smoothnessGradientCachedId;

		public bool IsActive()
		{
			return false;
		}

		public bool IsTileCompatible()
		{
			return false;
		}

		private void OnValidate()
		{
		}

		public void ApplyRaytracingPreset(RaytracingPreset preset)
		{
		}
	}
}
