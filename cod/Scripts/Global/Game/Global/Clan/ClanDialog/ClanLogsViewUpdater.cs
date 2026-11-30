using System;
using System.Collections.Generic;
using Core;
using Core.Updater;
using Framework.Core.Now;
using Game.Common;
using Game.Global.Clan.Model;
using Game.Global.Clan.ViewDescriptions;
using Game.Global.Sectors;
using Game.Global.SkinCenter.ViewDescriptions;
using Models.References.Clan;

namespace Game.Global.Clan.ClanDialog
{
	public class ClanLogsViewUpdater : IUpdater
	{
		private readonly ClanModel _clanModel;

		private readonly ClanDialogModel _dialogModel;

		private readonly ClanDialogView _dialogView;

		private readonly List<IDisposable> _lines;

		private readonly ClanLogTypeViewDescriptions _clanLogTypeViewDescriptions;

		private readonly ClanConquestObjectTypeViewDescriptions _conquestObjectTypeViewDescriptions;

		private readonly SectorsViewDescription _conquestSectorViewDescriptions;

		private readonly ClanRankViewDescriptions _clanRankViewDescriptions;

		private readonly ClanLogsViewDescription _lineContent;

		private ClanLogSlotDescription _lastLogSlot;

		private DateTime _currentDate;

		private DateTime _nowDate;

		private readonly INow _now;

		private byte[] _lastLogData;

		private ClanTabs _lastTab;

		public ClanLogsViewUpdater(ClanModel clanModel, ClanDialogModel dialogModel, ClanDialogView dialogView, GlobalScreenContent globalScreenContent, ClanLogsViewDescription lineContent, INow now, IRegisterDisposable registerDisposable)
		{
		}

		public void Update()
		{
		}

		private void UpdateLinesView()
		{
		}

		private void UpdateLineView(int slotIndex, ref int viewIndex)
		{
		}

		private IDisposable CreateEventContent(ClanLogValue value)
		{
			return null;
		}

		private IDisposable CreatePrimaryEventContent(ClanLogValue logValue)
		{
			return null;
		}

		private IDisposable CreateSimpleEventContent(ClanLogValue logValue)
		{
			return null;
		}

		private IDisposable CreateCashEventContent(ClanLogValue logValue)
		{
			return null;
		}

		private IDisposable CreateAddCoinsEventContent(ClanLogValue.AddCoins addCoins)
		{
			return null;
		}

		private string GetLocalize(ClanLogValue value)
		{
			return null;
		}
	}
}
