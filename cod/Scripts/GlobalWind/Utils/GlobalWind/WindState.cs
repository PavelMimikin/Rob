using System.Runtime.CompilerServices;
using Unity.Mathematics;

namespace Utils.GlobalWind
{
	[IsReadOnly]
	public struct WindState
	{
		public readonly float StartTime;

		private readonly float _duration;

		private readonly float _startWindStrength;

		private readonly float _endWindStrength;

		private readonly float2 _windDirection;

		public WindState(float startTime, float duration, float startWindStrength, float endWindStrength, float2 windDirection)
		{
			StartTime = 0f;
			_duration = 0f;
			_startWindStrength = 0f;
			_endWindStrength = 0f;
			_windDirection = default(float2);
		}

		public void Evaluate(float timeInTimeline, out float windStrength, out float2 windDirection)
		{
			windStrength = default(float);
			windDirection = default(float2);
		}
	}
}
