namespace System.Reflection.Metadata;

internal readonly struct ExceptionRegion
{
	private readonly ExceptionRegionKind _kind = ExceptionRegionKind.Catch;

	private readonly int _tryOffset = 0;

	private readonly int _tryLength = 0;

	private readonly int _handlerOffset = 0;

	private readonly int _handlerLength = 0;

	private readonly int _classTokenOrFilterOffset = 0;

	public ExceptionRegionKind Kind => ExceptionRegionKind.Catch;

	public int TryOffset => 0;

	public int TryLength => 0;

	public int HandlerOffset => 0;

	public int HandlerLength => 0;

	public int FilterOffset => 0;

	public EntityHandle CatchType => default;

	internal ExceptionRegion(ExceptionRegionKind kind, int tryOffset, int tryLength, int handlerOffset, int handlerLength, int classTokenOrFilterOffset)
	{
	}
}
