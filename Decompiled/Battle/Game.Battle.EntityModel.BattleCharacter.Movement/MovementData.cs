using UnityEngine;

namespace Game.Battle.EntityModel.BattleCharacter.Movement;

public readonly struct MovementData(float x, float y, float z, float vX, float vZ, long dt, long ts)
{
	public float X { get; } = 0f;

	public float Y { get; } = 0f;

	public float Z { get; } = 0f;

	public float Vx { get; } = 0f;

	public float Vz { get; } = 0f;

	public long Dt { get; } = 0L;

	public long Ts { get; } = 0L;

	private static float GetDt(long start, long end, long ts)
	{
		return 0f;
	}

	public static MovementData Lerp(MovementData from, MovementData to, long ts)
	{
		return default;
	}

	public static MovementData LerpInto(MovementData to, long ts)
	{
		return default;
	}

	public override string ToString()
	{
		return null;
	}

	public Vector3 ToVector3()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		return default;
	}
}
