using System;
using System.Runtime.CompilerServices;

namespace Content.Disposable
{
	public class DisposableContent<T> : IDisposableContent<T>, IDisposable
	{
		private readonly Action _disposeAction;

		[CompilerGenerated]
		private readonly T _003CValue_003Ek__BackingField;

		public T Value
		{
			[CompilerGenerated]
			get
			{
				return _003CValue_003Ek__BackingField;
			}
		}

		public DisposableContent(T value, Action disposeAction)
		{
		}

		public void Dispose()
		{
		}
	}
}
