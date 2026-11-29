using Framework.ENetCS.Managed;

namespace Framework.Network.Compression;

public abstract class Compression
{
	public static Compression None { get; }

	public static Compression RangeCoder { get; }

	private protected Compression()
	{
	}

	public abstract void ApplyTo(Host host);

	public static Compression Custom(ICodec codec)
	{
		return null;
	}
}
