using System;

namespace Utils.RenderersCullingSystem
{
	[Flags]
	public enum RenderersHideReason
	{
		Distance = 1,
		Room = 2
	}
}
