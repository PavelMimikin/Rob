using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace UnityEngine.Rendering
{
	public static class ColorUtils
	{
		public static float s_LightMeterCalibrationConstant;

		public static float s_LensAttenuation;

		public static float lensImperfectionExposureScale
		{
			get
			{
				return 0f;
			}
		}

		public static float StandardIlluminantY(float x)
		{
			return 0f;
		}

		public static Vector3 CIExyToLMS(float x, float y)
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0008: Unknown result type (might be due to invalid IL or missing references)
			return default(Vector3);
		}

		public static Vector3 ColorBalanceToLMSCoeffs(float temperature, float tint)
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0008: Unknown result type (might be due to invalid IL or missing references)
			return default(Vector3);
		}

		public static ValueTuple<Vector4, Vector4, Vector4> PrepareShadowsMidtonesHighlights([In][IsReadOnly] ref Vector4 inShadows, [In][IsReadOnly] ref Vector4 inMidtones, [In][IsReadOnly] ref Vector4 inHighlights)
		{
			return default(ValueTuple<Vector4, Vector4, Vector4>);
		}

		public static ValueTuple<Vector4, Vector4, Vector4> PrepareLiftGammaGain([In][IsReadOnly] ref Vector4 inLift, [In][IsReadOnly] ref Vector4 inGamma, [In][IsReadOnly] ref Vector4 inGain)
		{
			return default(ValueTuple<Vector4, Vector4, Vector4>);
		}

		public static ValueTuple<Vector4, Vector4> PrepareSplitToning([In][IsReadOnly] ref Vector4 inShadows, [In][IsReadOnly] ref Vector4 inHighlights, float balance)
		{
			return default(ValueTuple<Vector4, Vector4>);
		}

		public static float Luminance([In][IsReadOnly] ref Color color)
		{
			return 0f;
		}

		public static float ComputeEV100(float aperture, float shutterSpeed, float ISO)
		{
			return 0f;
		}

		public static float ConvertEV100ToExposure(float EV100)
		{
			return 0f;
		}

		public static float ConvertExposureToEV100(float exposure)
		{
			return 0f;
		}

		public static float ComputeEV100FromAvgLuminance(float avgLuminance)
		{
			return 0f;
		}

		public static float ComputeISO(float aperture, float shutterSpeed, float targetEV100)
		{
			return 0f;
		}

		public static uint ToHex(Color c)
		{
			return 0u;
		}

		public static Color ToRGBA(uint hex)
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0008: Unknown result type (might be due to invalid IL or missing references)
			return default(Color);
		}
	}
}
