using System.Runtime.InteropServices;

namespace System.Runtime.CompilerServices;

[StructLayout(LayoutKind.Auto)]
internal readonly struct ConfiguredAsyncDisposable
{
	private readonly IAsyncDisposable _source = null;

	private readonly bool _continueOnCapturedContext = false;

	internal ConfiguredAsyncDisposable(IAsyncDisposable source, bool continueOnCapturedContext)
	{
	}

	public ConfiguredValueTaskAwaitable DisposeAsync()
	{
		return default;
	}
}
