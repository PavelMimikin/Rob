using System.Runtime.CompilerServices;
using Game.Global.Codex.Views;
using Game.Shared.Models.Screens;
using Models.References;

namespace Game.Global.Codex
{
	public class CodexDialogModel : ScreenModel
	{
		[CompilerGenerated]
		private readonly TabData<CodexDialogView.CodexTabs> _003CCurrentTab_003Ek__BackingField;

		public CodexDescription SelectedPage { get; set; }

		public CodexBuffsDescription SelectedBuffPage { get; set; }

		public TabData<CodexDialogView.CodexTabs> CurrentTab
		{
			[CompilerGenerated]
			get
			{
				return _003CCurrentTab_003Ek__BackingField;
			}
		}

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
}
