using System.Numerics;
using System.Runtime.CompilerServices;
using UnityEngine;

namespace Game.Battle.EntityModel.BattleCharacter;

public readonly struct RotationData
{
	public Quaternion Rotation
	{
		[CompilerGenerated]
		get
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			return field;
		}
	}

	public long Ts { get; }

	public RotationData(Vector3 direction, long ts)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		Rotation = default;
		Ts = 0L;
	}

	public RotationData(Quaternion rotation, long ts)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		Rotation = default;
		Ts = 0L;
	}

	public override bool Equals(object obj)
	{
		return false;
	}

	public bool Equals(RotationData other)
	{
		return false;
	}

	public override int GetHashCode()
	{
		return 0;
	}

	public static RotationData Interpolate(RotationData from, RotationData to, long ts)
	{
		return default;
	}

	public static RotationData WithNewTs(RotationData source, long ts)
	{
		return default;
	}

	private static float GetDt(long start, long end, long ts)
	{
		return 0f;
	}
}
