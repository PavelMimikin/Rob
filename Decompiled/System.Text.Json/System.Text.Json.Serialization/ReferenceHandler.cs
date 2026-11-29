namespace System.Text.Json.Serialization;

public abstract class ReferenceHandler
{
	internal JsonKnownReferenceHandler HandlingStrategy;

	private static readonly ReferenceHandler Preserve;

	private static readonly ReferenceHandler IgnoreCycles;

	public abstract ReferenceResolver CreateResolver();

	internal virtual ReferenceResolver CreateResolver(bool writing)
	{
		return null;
	}
}
