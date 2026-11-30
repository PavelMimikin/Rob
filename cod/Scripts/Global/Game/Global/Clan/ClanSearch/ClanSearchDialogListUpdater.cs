using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Content;
using Content.Disposable;
using Core;
using Core.Updater;
using Framework.Core.Now;
using Game.Common;
using Game.Global.Clan.Model;
using Game.UI;

namespace Game.Global.Clan.ClanSearch
{
	public class ClanSearchDialogListUpdater : IUpdater
	{
		private readonly ClanModel _clanModel;

		private readonly ClanSearchDialogView _dialogView;

		private readonly ClanSearchDialogModel _dialogModel;

		private readonly ClickableItemsModel<string> _clickableItemsModel;

		private readonly IComponentInstantiateContent<ClanSearchLineView> _searchLineContent;

		private readonly GlobalScreenContent _globalScreenContent;

		private readonly INow _now;

		[TupleElementNames(new string[] { "model", "content" })]
		private readonly List<ValueTuple<ClanPreviewModel, IDisposableContent<ClanSearchLineView>>> _lines;

		public ClanSearchDialogListUpdater(ClanModel clanModel, ClanSearchDialogView dialogView, ClanSearchDialogModel dialogModel, ClickableItemsModel<string> clickableItemsModel, IComponentInstantiateContent<ClanSearchLineView> searchLineContent, GlobalScreenContent globalScreenContent, IRegisterDisposable registerDisposable, INow now)
		{
		}

		public void Update()
		{
		}

		private void Clear()
		{
		}

		private void Redraw()
		{
		}

		private void UpdateSelections()
		{
		}
	}
}
