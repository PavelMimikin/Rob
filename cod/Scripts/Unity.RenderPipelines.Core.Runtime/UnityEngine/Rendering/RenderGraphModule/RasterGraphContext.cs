using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using UnityEngine.Scripting.APIUpdating;

namespace UnityEngine.Rendering.RenderGraphModule
{
	[MovedFrom(true, "UnityEngine.Experimental.Rendering.RenderGraphModule", "UnityEngine.Rendering.RenderGraphModule", null)]
	public struct RasterGraphContext : IDerivedRendergraphContext
	{
		private InternalRenderGraphContext wrappedContext;

		public RasterCommandBuffer cmd;

		internal static RasterCommandBuffer rastercmd;

		public RenderGraphDefaultResources defaultResources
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
