using System.Collections.Generic;
using Content;
using Content.Disposable;
using Core;
using Core.Updater;
using Game.Global.Codex.Views;
using Game.UI;
using UI;

namespace Game.Global.Codex.Updaters
{
	public class CodexDialogBuffsViewUpdater : IUpdater
	{
		private readonly CodexDialogModel _codexDialogModel;

		private readonly CodexBuffsViewDescriptions _descriptions;

		private readonly IComponentInstantiateContent<CodexBuffPageElementView> _codexPageElementTemplate;

		private readonly CodexDialogView _view;

		private readonly IBuffAdapter _buffAdapter;

		private readonly CodexLoader _loader;

		private readonly TabView<CodexDialogView.CodexTabs> _hintsButton;

		private readonly Dictionary<CodexBuffsDescription, IDisposableContent<CodexPageElementView>> _contents;

		private CodexBuffsDescription _selectedPage;

		private CodexDialogView.CodexTabs? _currentTab;

		public CodexDialogBuffsViewUpdater(GlobalModel globalModel, ClickableItemsModel<CodexBuffsDescription> clickableItemsModel, CodexBuffsViewDescriptions descriptions, IComponentInstantiateContent<CodexBuffPageElementView> codexPageElementTemplate, CodexDialogView view, IBuffAdapter buffAdapter, IRegisterDisposable registerDisposable)
		{
		}

		private void FillLabels(ClickableItemsModel<CodexBuffsDescription> clickableItemsModel)
		{
		}

		public void Update()
		{
		}

		private void SelectCurrentPage()
		{
		}

		private IText GetDescription(CodexBuffsDescription selectedPage, CodexBuffsViewDescriptions.CodexBuffsViewDescription viewDescription)
		{
			return null;
		}
	}
}
