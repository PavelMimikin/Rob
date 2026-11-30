using Framework.Ecs.Tick;

namespace Models.Utils.Systems
{
	public class SetTick : ITick
	{
		public long Ts { get; set; }

		public long TickIndex { get; set; }

		public long ElapsedTime { get; set; }

		public long Period { get; set; }
	}
}
