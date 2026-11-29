using Game.Global.Codex.Views;
using Game.Shared.Models.Screens;
using Models.References;

namespace Game.Global.Codex;

public class CodexDialogModel : ScreenModel
{
	public CodexDescription SelectedPage { get; set; }

	public CodexBuffsDescription SelectedBuffPage { get; set; }

	public TabData<CodexDialogView.CodexTabs> CurrentTab { get; }

	public void Open(CodexDialogView.CodexTabs tab)
	{
	}

	public void Open(CodexDialogView.CodexTabs tab, CodexBuffsDescription buffsDescription)
	{
	}

	public void Clear()
	{
	}
}
