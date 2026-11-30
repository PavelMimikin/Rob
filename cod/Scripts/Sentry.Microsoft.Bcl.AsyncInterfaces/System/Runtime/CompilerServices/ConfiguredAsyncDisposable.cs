using System.Runtime.InteropServices;

namespace System.Runtime.CompilerServices
{
	[StructLayout(LayoutKind.Auto)]
	[IsReadOnly]
	internal struct ConfiguredAsyncDisposable
	{
		private readonly IAsyncDisposable _source;

		private readonly bool _continueOnCapturedContext;

		internal ConfiguredAsyncDisposable(IAsyncDisposable source, bool continueOnCapturedContext)
		{
			_source = null;
			_continueOnCapturedContext = false;
		}

		public ConfiguredValueTaskAwaitable DisposeAsync()
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0008: Unknown result type (might be due to invalid IL or missing references)
			return default(ConfiguredValueTaskAwaitable);
		}
	}
}
