using System;

namespace Tripolygon.UModelerX.Runtime;

public class UMXCommandReleasedEventArgs : EventArgs
{
	public bool Backup { get; }

	public UMXCommandReleasedEventArgs(bool backup)
	{
	}
}
