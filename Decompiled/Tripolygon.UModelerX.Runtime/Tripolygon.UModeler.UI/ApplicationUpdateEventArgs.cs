using System;

namespace Tripolygon.UModeler.UI;

public sealed class ApplicationUpdateEventArgs : EventArgs
{
	public float DeltaTime { get; }

	public ApplicationUpdateEventArgs(float deltaTime)
	{
	}
}
