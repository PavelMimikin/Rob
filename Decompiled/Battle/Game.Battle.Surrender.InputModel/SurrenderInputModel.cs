using Game.Battle.Inputs;

namespace Game.Battle.Surrender.InputModel;

public class SurrenderInputModel
{
	public class KeyboardInputModel
	{
		public Game.Battle.Inputs.InputModel StartSurrender { get; }

		public Game.Battle.Inputs.InputModel StopSurrender { get; }

		public Game.Battle.Inputs.InputModel StopSurrenderWithBackAction { get; }
	}

	public class TouchInputModel
	{
		public Game.Battle.Inputs.InputModel Surrender { get; }
	}

	public KeyboardInputModel KeyboardInput { get; }

	public TouchInputModel TouchInput { get; }
}
