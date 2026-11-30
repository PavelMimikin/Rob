namespace Framework.Ecs.Tick
{
	public interface ITick
	{
		long Period { get; }

		long Ts { get; }

		long TickIndex { get; }

		long ElapsedTime { get; }
	}
}
