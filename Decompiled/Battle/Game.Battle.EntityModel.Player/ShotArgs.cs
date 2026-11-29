using System.Numerics;

namespace Game.Battle.EntityModel.Player;

public readonly struct ShotArgs(long ts, Vector3 position, Vector3 lookDirection)
{
	public long Ts { get; } = 0L;

	public Vector3 Position { get; } = default;

	public Vector3 LookDirection { get; } = default;
}
