using System;
using Game.Global.Inputs;
using UnityEngine.InputSystem;

namespace Game.Global.SettingsDialog;

public class InputActionBinder
{
	private readonly InputsEnabledModel _inputsEnabledModel;

	private InputActionRebindingExtensions.RebindingOperation _rebindingOperation;

	private Action<bool> _onCompleteRebindingAction;

	private bool _isRebinding;

	private (InputAction action, int bindingIndex, InputControl cancelControl, Action<bool> onCompleteRebindingAction, bool hasMouseScroll) _inputParameters;

	public InputActionBinder(InputsEnabledModel inputsEnabledModel)
	{
	}

	public void StartRebinding(InputAction action, int bindingIndex, InputControl cancelControl, Action<bool> onCompleteRebindingAction, bool hasMouseScroll, bool excludeLMB)
	{
	}

	private void RebindComplete(InputActionRebindingExtensions.RebindingOperation operation)
	{
	}

	public void ExcludeLMB()
	{
	}

	public void IncludeLMB()
	{
	}

	public void CancelRebinding()
	{
	}

	public void ForceStopRebinding()
	{
	}
}
