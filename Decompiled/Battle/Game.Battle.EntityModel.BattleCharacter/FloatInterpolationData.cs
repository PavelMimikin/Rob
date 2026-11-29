namespace Game.Battle.EntityModel.BattleCharacter;

public readonly struct FloatInterpolationData(float data, long ts)
{
	public float Data { get; } = 0f;

	public long Ts { get; } = 0L;

	public override bool Equals(object obj)
	{
		return false;
	}

	public bool Equals(FloatInterpolationData other)
	{
		return false;
	}

	public override int GetHashCode()
	{
		return 0;
	}

	public static FloatInterpolationData Interpolate(FloatInterpolationData from, FloatInterpolationData to, long ts)
	{
		return default;
	}

	public static FloatInterpolationData WithNewTs(FloatInterpolationData source, long ts)
	{
		return default;
	}

	private static float GetDt(long start, long end, long ts)
	{
		return 0f;
	}
}
