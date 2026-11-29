using System;
using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.Rendering.Universal;

namespace Game.Rendering.WaterRendererFeature;

public class WaterRendererFeature : ScriptableRendererFeature
{
	[Serializable]
	public class Settings
	{
		[field: SerializeField]
		public LayerMask LayerMask
		{
			[CompilerGenerated]
			get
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

		[field: SerializeField]
		public RenderPassEvent TextureWriteRenderPassEvent { get; private set; }
	}

	public const string WaterDepthOnlyTextureName = "_WaterDepthOnlyTexture";

	public static readonly int WaterDepthOnlyTextureID;

	[SerializeField]
	private Settings _settings;

	private WaterDepthOnlyPass _waterDepthOnlyPass;

	private WaterShadingPass _waterShadingPass;

	public override void Create()
	{
	}

	public override void AddRenderPasses(ScriptableRenderer renderer, ref RenderingData renderingData)
	{
	}
}
