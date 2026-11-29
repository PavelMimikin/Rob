namespace UnityEngine.InputSystem.Processors;

public class StickDeadzoneProcessor : InputProcessor<Vector2>
{
	public float min;

	public float max;

	private float minOrDefault => 0f;

	private float maxOrDefault => 0f;

	public override Vector2 Process(Vector2 value, InputControl control = null)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		return default;
	}

	private float GetDeadZoneAdjustedValue(float value)
	{
		return 0f;
	}

	public override string ToString()
	{
		return null;
	}
}
