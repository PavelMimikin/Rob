using System;
using System.Threading.Tasks;

namespace DevToDev.Core.External.Tools.Dispatcher
{
	internal interface IMainThreadDispatcher
	{
		Task<T> InvokeInMainThread<T>(Func<T> method);
	}
}
