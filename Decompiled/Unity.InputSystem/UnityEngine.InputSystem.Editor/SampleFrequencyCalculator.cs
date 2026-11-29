using UnityEngine.InputSystem.LowLevel;

namespace UnityEngine.InputSystem.Editor;

internal struct SampleFrequencyCalculator(float targetFrequency, double realtimeSinceStartup)
{
	private double m_LastUpdateTime = 0.0;

	private int m_SampleCount = 0;

	public float targetFrequency { get; private set; } = 0f;

	public float frequency { get; private set; } = 0f;

	public void ProcessSample(InputEventPtr eventPtr)
	{
	}

	public bool Update()
	{
		return false;
	}

	public bool Update(double realtimeSinceStartup)
	{
		return false;
	}
}
