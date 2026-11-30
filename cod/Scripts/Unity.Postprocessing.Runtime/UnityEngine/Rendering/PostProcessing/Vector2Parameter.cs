using System;

namespace UnityEngine.Rendering.PostProcessing
{
	[Serializable]
	public sealed class Vector2Parameter : ParameterOverride<Vector2>
	{
		public override void Interp(Vector2 from, Vector2 to, float t)
		{
		}

		public static implicit operator Vector3(Vector2Parameter prop)
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0008: Unknown result type (might be due to invalid IL or missing references)
			return default(Vector3);
		}

		public static implicit operator Vector4(Vector2Parameter prop)
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0008: Unknown result type (might be due to invalid IL or missing references)
			return default(Vector4);
		}
	}
}
