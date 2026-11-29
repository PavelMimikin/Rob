using System;

namespace Tripolygon.UModeler.UI;

public sealed class ApplicationInitializedEventArgs : EventArgs
{
	public bool IsReloading { get; }

	public bool IsPlaying { get; }

	public ApplicationInitializedEventArgs()
	{
	}

	public ApplicationInitializedEventArgs(bool isReloading, bool isPlaying)
	{
	}
}
