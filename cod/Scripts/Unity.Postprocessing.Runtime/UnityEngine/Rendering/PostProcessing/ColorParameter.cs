using System;

namespace UnityEngine.Rendering.PostProcessing
{
	[Serializable]
	public sealed class ColorParameter : ParameterOverride<Color>
	{
		public override void Interp(Color from, Color to, float t)
		{
		}

		public static implicit operator Vector4(ColorParameter prop)
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0008: Unknown result type (might be due to invalid IL or missing references)
			return default(Vector4);
		}
	}
}
