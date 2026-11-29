using System;

namespace DevToDev.Core.External.Tools.Inject.Bindings;

internal class BindingIdentifier
{
	public Type Type { get; }

	public string Key { get; }

	public BindingIdentifier(Type type, string key)
	{
	}

	public override string ToString()
	{
		return null;
	}
}
