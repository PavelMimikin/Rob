namespace System.Reflection.Internal;

internal readonly struct StreamConstraints(object? guardOpt, long startPosition, int imageSize)
{
	public readonly object? GuardOpt = null;

	public readonly long ImageStart = 0L;

	public readonly int ImageSize = 0;
}
