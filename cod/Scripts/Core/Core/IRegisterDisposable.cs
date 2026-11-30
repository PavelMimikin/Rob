using System;

namespace Core
{
	public interface IRegisterDisposable : IDisposable
	{
		bool IsDisposed { get; }

		void Register(Action action);
	}
}
