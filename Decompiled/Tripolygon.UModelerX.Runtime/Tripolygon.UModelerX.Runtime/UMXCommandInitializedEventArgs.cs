using System;

namespace Tripolygon.UModelerX.Runtime;

public class UMXCommandInitializedEventArgs : EventArgs
{
	public string[] UndoItems { get; }

	public string[] RedoItems { get; }

	public UMXCommandInitializedEventArgs(string[] undoItems, string[] redoItems)
	{
	}
}
