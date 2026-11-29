namespace UnityEngine.Rendering.RenderGraphModule;

internal readonly struct TextureAccess
{
	public readonly TextureHandle textureHandle = default;

	public readonly int mipLevel = 0;

	public readonly int depthSlice = 0;

	public readonly AccessFlags flags = AccessFlags.None;

	public TextureAccess(in TextureHandle handle, AccessFlags flags, int mipLevel, int depthSlice)
	{
	}

	public TextureAccess(in TextureAccess access, in TextureHandle handle)
	{
	}
}
