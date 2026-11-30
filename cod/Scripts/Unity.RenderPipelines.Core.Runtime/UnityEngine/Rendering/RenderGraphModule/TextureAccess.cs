using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace UnityEngine.Rendering.RenderGraphModule
{
	[IsReadOnly]
	internal struct TextureAccess
	{
		public readonly TextureHandle textureHandle;

		public readonly int mipLevel;

		public readonly int depthSlice;

		public readonly AccessFlags flags;

		public TextureAccess([In][IsReadOnly] ref TextureHandle handle, AccessFlags flags, int mipLevel, int depthSlice)
		{
			textureHandle = default(TextureHandle);
			this.mipLevel = 0;
			this.depthSlice = 0;
			this.flags = AccessFlags.None;
		}

		public TextureAccess([In][IsReadOnly] ref TextureAccess access, [In][IsReadOnly] ref TextureHandle handle)
		{
			textureHandle = default(TextureHandle);
			mipLevel = 0;
			depthSlice = 0;
			flags = AccessFlags.None;
		}
	}
}
