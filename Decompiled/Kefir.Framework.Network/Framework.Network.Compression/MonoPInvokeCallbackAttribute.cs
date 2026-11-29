using System;

namespace Framework.Network.Compression;

[AttributeUsage(AttributeTargets.Method)]
internal class MonoPInvokeCallbackAttribute : Attribute
{
	public Type DelegateType { get; }

	public MonoPInvokeCallbackAttribute(Type delegateType)
	{
	}
}
