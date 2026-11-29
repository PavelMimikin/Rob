using Unity.Mathematics;

namespace Utils.GlobalWind;

public readonly struct WindState(float startTime, float duration, float startWindStrength, float endWindStrength, float2 windDirection)
{
	public readonly float StartTime = 0f;

	private readonly float _duration = 0f;

	private readonly float _startWindStrength = 0f;

	private readonly float _endWindStrength = 0f;

	private readonly float2 _windDirection = default;

	public void Evaluate(float timeInTimeline, out float windStrength, out float2 windDirection)
	{
		windStrength = default;
		windDirection = default;
	}
}
