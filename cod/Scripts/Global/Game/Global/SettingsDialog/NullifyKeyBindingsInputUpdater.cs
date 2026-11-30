using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Core.Pool;
using Core.Updater;
using Game.Global.Settings;
using Game.Shared.Models;
using UnityEngine.InputSystem;

namespace Game.Global.SettingsDialog
{
	public class NullifyKeyBindingsInputUpdater : UpdaterPoolItem, IUpdater
	{
		private List<InputActionBindingPair> _bindingPairs;

		[TupleElementNames(new string[] { "action", "binderIndex", "subAction", "subActionBinderIndex" })]
		private Dictionary<ValueTuple<InputAction, int>, ValueTuple<InputAction, int>> _relatedActions;

		private GameSetting _gameSetting;

		private GlobalUISoundModel _soundModel;

		public NullifyKeyBindingsInputUpdater Init(List<InputActionBindingPair> bindingPairs, [TupleElementNames(new string[] { "action", "binderIndex", "subAction", "subActionBinderIndex" })] Dictionary<ValueTuple<InputAction, int>, ValueTuple<InputAction, int>> relatedActions, GameSetting gameSetting, GlobalUISoundModel soundModel)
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
}
