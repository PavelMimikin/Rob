using System;
using System.Runtime.CompilerServices;

namespace Content.Disposable
{
	public class DisposableBehaviorContent<T> : IDisposableContent<T>, IDisposable
	{
		private readonly IDisposeBehavior<T> _behavior;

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

		public DisposableBehaviorContent(T value, IDisposeBehavior<T> behavior)
		{
		}

		public void Dispose()
		{
		}
	}
}
