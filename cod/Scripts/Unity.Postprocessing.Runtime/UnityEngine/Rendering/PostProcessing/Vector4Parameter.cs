using System;

namespace UnityEngine.Rendering.PostProcessing
{
	[Serializable]
	public sealed class Vector4Parameter : ParameterOverride<Vector4>
	{
		public override void Interp(Vector4 from, Vector4 to, float t)
		{
		}

		public static implicit operator Vector2(Vector4Parameter prop)
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0008: Unknown result type (might be due to invalid IL or missing references)
			return default(Vector2);
		}

		public static implicit operator Vector3(Vector4Parameter prop)
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0008: Unknown result type (might be due to invalid IL or missing references)
			return default(Vector3);
		}
	}
}
