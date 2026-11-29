using System;

namespace Tripolygon.UModelerX.Runtime;

public class UMXCommandEventArgs : EventArgs
{
	public ICommand Command { get; }

	public object CommandObject { get; }

	public string CommandName { get; }

	public UMXCommandEventArgs(object commandObject, string commandName)
	{
	}
}
