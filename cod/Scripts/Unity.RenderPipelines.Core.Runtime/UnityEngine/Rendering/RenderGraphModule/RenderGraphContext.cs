using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using UnityEngine.Scripting.APIUpdating;

namespace UnityEngine.Rendering.RenderGraphModule
{
	[MovedFrom(true, "UnityEngine.Experimental.Rendering.RenderGraphModule", "UnityEngine.Rendering.RenderGraphModule", null)]
	[Obsolete("RenderGraphContext is deprecated, use RasterGraphContext/ComputeGraphContext/UnsafeGraphContext instead.")]
	public struct RenderGraphContext : IDerivedRendergraphContext
	{
		private InternalRenderGraphContext wrappedContext;

		public ScriptableRenderContext renderContext
		{
			get
			{
				//IL_0002: Unknown result type (might be due to invalid IL or missing references)
				//IL_0008: Unknown result type (might be due to invalid IL or missing references)
				return default(ScriptableRenderContext);
			}
		}

		public CommandBuffer cmd
		{
			get
			{
				return null;
			}
		}

		public RenderGraphObjectPool renderGraphPool
		{
			get
			{
				return null;
			}
		}

		public RenderGraphDefaultResources defaultResources
		{
			get
			{
				return null;
			}
		}

		public void FromInternalContext(InternalRenderGraphContext context)
		{
		}

		[IsReadOnly]
		public TextureUVOrigin GetTextureUVOrigin([In][IsReadOnly] ref TextureHandle textureHandle)
		{
			return TextureUVOrigin.BottomLeft;
		}

		TextureUVOrigin IDerivedRendergraphContext.GetTextureUVOrigin([In][IsReadOnly] ref TextureHandle textureHandle)
		{
			return TextureUVOrigin.BottomLeft;
		}
	}
}
