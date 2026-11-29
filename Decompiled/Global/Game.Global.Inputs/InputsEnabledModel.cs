namespace Game.Global.Inputs;

public class InputsEnabledModel
{
	public InputEnabledModel Battle { get; }

	public InputEnabledModel CharacterControl { get; }

	public InputEnabledModel[] Models { get; }

	public InputsEnabledModel(InputActions inputActions)
	{
	}

	public void EnableAll()
	{
	}

	public void DisableAll()
	{
	}
}
