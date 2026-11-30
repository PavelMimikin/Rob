using System.Runtime.CompilerServices;
using Framework.Async.Awaiter;
using Framework.Core.Unit;

namespace Framework.Core.Timer
{
	public interface ITimer : IAwaiter<Framework.Core.Unit.Unit>, INotifyCompletion
	{
		void Stop();
	}
}
