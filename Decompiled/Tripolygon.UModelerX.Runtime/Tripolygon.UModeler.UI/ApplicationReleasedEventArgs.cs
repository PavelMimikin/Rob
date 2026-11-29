using System;

namespace Tripolygon.UModeler.UI;

public sealed class ApplicationReleasedEventArgs : EventArgs
{
	public bool IsReloading { get; }

	public ApplicationReleasedEventArgs()
	{
	}

	public ApplicationReleasedEventArgs(bool isReloading)
	{
	}
}
