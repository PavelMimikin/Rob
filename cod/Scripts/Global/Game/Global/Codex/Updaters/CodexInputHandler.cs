using System;
using System.Runtime.CompilerServices;
using Core.Updater;
using Game.Global.Codex.Views;
using Game.UI;
using Inputs;
using Models.References;

namespace Game.Global.Codex.Updaters
{
	public class CodexInputHandler : IInputHandler
	{
		private readonly GlobalModel _globalModel;

		private readonly CodexDialogModel _model;

		[CompilerGenerated]
		private readonly ValueTuple<InputMask, IUpdater>[] _003CHandlers_003Ek__BackingField;

		public ValueTuple<InputMask, IUpdater>[] Handlers
		{
			[CompilerGenerated]
			get
			{
				return _003CHandlers_003Ek__BackingField;
			}
		}

		public InputHandlerPriority Priority
		{
			get
			{
				return InputHandlerPriority.Common;
			}
		}

		public CodexInputHandler(GlobalModel globalModel, CodexDialogModel model, CodexDialogView view, ClickableItemsModel<CodexDescription> clickableItemsModel, ClickableItemsModel<CodexBuffsDescription> clickableBuffsItemsModel, InputActions.BattleActions actions)
		{
		}

		private void OnSelectCodexEntry(CodexDescription codex)
		{
		}

		private void OnSelectCodexBuffPage(CodexBuffsDescription codex)
		{
		}

		private void OnExitButtonClicked()
		{
		}
	}
}
