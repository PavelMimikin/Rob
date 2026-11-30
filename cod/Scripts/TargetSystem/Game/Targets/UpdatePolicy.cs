using System.Runtime.CompilerServices;

namespace Game.Targets
{
	[IsReadOnly]
	public struct UpdatePolicy
	{
		public int FrameIndex { get; set; }

		public int FrameInterval { get; set; }
	}
}
