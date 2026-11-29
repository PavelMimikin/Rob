namespace Tripolygon.UModelerX.Runtime;

public class UMXCommandExecutedEventArgs : UMXCommandEventArgs
{
	public bool IsRedoing { get; }

	public UMXCommandExecutedEventArgs(object commandObject, string commandName, bool isRedoing)
		: base(null, null)
	{
	}
}
