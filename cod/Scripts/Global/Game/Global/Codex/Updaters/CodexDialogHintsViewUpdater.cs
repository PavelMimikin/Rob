using System.Collections.Generic;
using Content;
using Content.Disposable;
using Core;
using Core.Updater;
using Game.Global.Codex.Models;
using Game.Global.Codex.Views;
using Game.UI;
using Models.References;

namespace Game.Global.Codex.Updaters
{
	public class CodexDialogHintsViewUpdater : IUpdater
	{
		private readonly CodexDialogModel _codexDialogModel;

		private readonly ClientCodexModel _codexModel;

		private readonly CodexViewDescriptions _descriptions;

		private readonly IComponentInstantiateContent<CodexPageElementView> _codexPageElementTemplate;

		private readonly CodexDialogView _view;

		private readonly CodexLoader _loader;

		private readonly TabView<CodexDialogView.CodexTabs> _hintsButton;

		private readonly Dictionary<CodexDescription, IDisposableContent<CodexPageElementView>> _contents;

		private CodexDescription _selectedPage;

		private CodexDialogView.CodexTabs? _currentTab;

		public CodexDialogHintsViewUpdater(GlobalModel globalModel, ClickableItemsModel<CodexDescription> clickableItemsModel, CodexViewDescriptions descriptions, IComponentInstantiateContent<CodexPageElementView> codexPageElementTemplate, CodexDialogView view, IRegisterDisposable registerDisposable)
		{
		}

		private void FillLabels(ClickableItemsModel<CodexDescription> clickableItemsModel)
		{
		}

		private bool IsAllViewed()
		{
			return false;
		}

		public void Update()
		{
		}

		private void SelectCurrentPage()
		{
		}
	}
}
