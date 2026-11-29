using System.Collections.Generic;
using Core.Pool;
using Core.Updater;
using Game.Global.Settings;
using Game.Shared.Models;
using UnityEngine.InputSystem;

namespace Game.Global.SettingsDialog;

public class NullifyKeyBindingsInputUpdater : UpdaterPoolItem, IUpdater
{
	private List<InputActionBindingPair> _bindingPairs;

	private Dictionary<(InputAction action, int binderIndex), (InputAction subAction, int subActionBinderIndex)> _relatedActions;

	private GameSetting _gameSetting;

	private GlobalUISoundModel _soundModel;

	public NullifyKeyBindingsInputUpdater Init(List<InputActionBindingPair> bindingPairs, Dictionary<(InputAction action, int binderIndex), (InputAction subAction, int subActionBinderIndex)> relatedActions, GameSetting gameSetting, GlobalUISoundModel soundModel)
	{
		return null;
	}

	protected override void Dispose()
	{
	}

	protected override void OnUpdate()
	{
	}

	private void ApplyRelatedBinding(InputAction action, int binderIndex)
	{
	}

	void IUpdater.Update()
	{
	}
}
