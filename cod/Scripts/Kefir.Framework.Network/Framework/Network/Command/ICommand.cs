using System;

namespace Framework.Network.Command
{
	public interface ICommand : IDisposable
	{
		void Execute(long ts);
	}
}
