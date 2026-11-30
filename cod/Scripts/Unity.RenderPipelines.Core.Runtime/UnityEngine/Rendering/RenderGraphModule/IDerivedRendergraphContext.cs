using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace UnityEngine.Rendering.RenderGraphModule
{
	internal interface IDerivedRendergraphContext
	{
		void FromInternalContext(InternalRenderGraphContext context);

		TextureUVOrigin GetTextureUVOrigin([In][IsReadOnly] ref TextureHandle textureHandle);
	}
}
