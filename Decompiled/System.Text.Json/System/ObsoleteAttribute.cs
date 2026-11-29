namespace System;

[AttributeUsage(AttributeTargets.Class | AttributeTargets.Struct | AttributeTargets.Enum | AttributeTargets.Constructor | AttributeTargets.Method | AttributeTargets.Property | AttributeTargets.Field | AttributeTargets.Event | AttributeTargets.Interface | AttributeTargets.Delegate, Inherited = false)]
internal sealed class ObsoleteAttribute : Attribute
{
	private readonly string Message;

	private readonly bool IsError;

	public string DiagnosticId { set; }

	public string UrlFormat { set; }

	public ObsoleteAttribute(string message)
	{
	}

	public ObsoleteAttribute(string message, bool error)
	{
	}
}
