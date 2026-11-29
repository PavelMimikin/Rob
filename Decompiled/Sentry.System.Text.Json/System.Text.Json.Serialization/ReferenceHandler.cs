namespace System.Text.Json.Serialization;

internal abstract class ReferenceHandler
{
	internal ReferenceHandlingStrategy HandlingStrategy;

	public static ReferenceHandler Preserve { get; }

	public static ReferenceHandler IgnoreCycles { get; }

	public abstract ReferenceResolver CreateResolver();

	internal virtual ReferenceResolver CreateResolver(bool writing)
	{
		return null;
	}
}
internal sealed class ReferenceHandler<T> : ReferenceHandler where T : ReferenceResolver, new()
{
	public override ReferenceResolver CreateResolver()
	{
		return null;
	}
}
