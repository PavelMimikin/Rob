namespace Game.Battle.Inputs;

public class InputModel
{
	public enum InputMode
	{
		Holding,
		Press,
		PressAndHolding
	}

	private bool _isTriggered;

	private int _frameCount;

	public InputMode Mode { get; set; }

	public bool IsTriggered
	{
		get
		{
			return false;
		}
		set
		{
		}
	}

	public bool WasTriggeredLastFrame => false;
}
