using Core.Updater;
using Game.Global.Codex.Views;
using Game.UI;
using Inputs;
using Models.References;

namespace Game.Global.Codex.Updaters;

public class CodexInputHandler : IInputHandler
{
	private readonly GlobalModel _globalModel;

	private readonly CodexDialogModel _model;

	public (InputMask, IUpdater)[] Handlers { get; }

	public InputHandlerPriority Priority => InputHandlerPriority.Common;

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
