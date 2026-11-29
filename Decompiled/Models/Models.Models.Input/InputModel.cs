using Models.Prediction;

namespace Models.Models.Input;

public class InputModel
{
	private BattleInputData _inputData;

	private bool _hasInput;

	public void SetInput(in BattleInputData inputData)
	{
	}

	public bool TryGetInput(out BattleInputData inputData)
	{
		inputData = default;
		return false;
	}

	public void Clear()
	{
	}
}
