using System;
using System.Runtime.CompilerServices;
using Game.Global.Inputs;
using UnityEngine.InputSystem;

namespace Game.Global.SettingsDialog
{
	public class InputActionBinder
	{
		private readonly InputsEnabledModel _inputsEnabledModel;

		private InputActionRebindingExtensions.RebindingOperation _rebindingOperation;

		private Action<bool> _onCompleteRebindingAction;

		private bool _isRebinding;

		[TupleElementNames(new string[] { "action", "bindingIndex", "cancelControl", "onCompleteRebindingAction", "hasMouseScroll" })]
		private ValueTuple<InputAction, int, InputControl, Action<bool>, bool> _inputParameters;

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
}
