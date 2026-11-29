using System;
using System.Runtime.CompilerServices;
using UnityEngine.Scripting.APIUpdating;

namespace UnityEngine.Rendering.Universal;

[Serializable]
[MovedFrom(true, "UnityEngine.Experimental.Rendering.Universal", "Unity.RenderPipelines.Universal.Runtime", null)]
public struct Light2DBlendStyle
{
	internal enum TextureChannel
	{
		None,
		R,
		G,
		B,
		A,
		OneMinusR,
		OneMinusG,
		OneMinusB,
		OneMinusA
	}

	internal struct MaskChannelFilter
	{
		public Vector4 mask
		{
			[CompilerGenerated]
			readonly get
			{
				//IL_0001: Unknown result type (might be due to invalid IL or missing references)
				return field;
			}
			[CompilerGenerated]
			private set
			{
				//IL_0001: Unknown result type (might be due to invalid IL or missing references)
				//IL_0002: Unknown result type (might be due to invalid IL or missing references)
				field = value;
			}
		}

		public Vector4 inverted
		{
			[CompilerGenerated]
			readonly get
			{
				//IL_0001: Unknown result type (might be due to invalid IL or missing references)
				return field;
			}
			[CompilerGenerated]
			private set
			{
				//IL_0001: Unknown result type (might be due to invalid IL or missing references)
				//IL_0002: Unknown result type (might be due to invalid IL or missing references)
				field = value;
			}
		}

		public MaskChannelFilter(Vector4 m, Vector4 i)
		{
			//IL_0003: Unknown result type (might be due to invalid IL or missing references)
			//IL_0009: Unknown result type (might be due to invalid IL or missing references)
			//IL_000a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0012: Unknown result type (might be due to invalid IL or missing references)
			//IL_0018: Unknown result type (might be due to invalid IL or missing references)
			//IL_0019: Unknown result type (might be due to invalid IL or missing references)
			mask = default;
			inverted = default;
		}
	}

	internal enum BlendMode
	{
		Additive,
		Multiply,
		Subtractive
	}

	[Serializable]
	internal struct BlendFactors
	{
		public float multiplicative;

		public float additive;
	}

	public string name;

	[SerializeField]
	internal TextureChannel maskTextureChannel;

	[SerializeField]
	internal BlendMode blendMode;

	internal Vector2 blendFactors
	{
		get
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0008: Unknown result type (might be due to invalid IL or missing references)
			return default;
		}
	}

	internal MaskChannelFilter maskTextureChannelFilter => default;
}
