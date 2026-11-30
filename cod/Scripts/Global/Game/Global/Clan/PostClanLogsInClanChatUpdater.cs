using System;
using System.Runtime.CompilerServices;
using Core.Updater;
using Framework.Core.Now;
using Game.Common;
using Game.Global.Chat;
using Game.Global.Clan.Model;
using Game.Global.Clan.ViewDescriptions;
using Game.Global.Sectors;
using Models.References.Clan;

namespace Game.Global.Clan
{
	public class PostClanLogsInClanChatUpdater : IUpdater
	{
		private readonly ClanModel _clanModel;

		private readonly SystemChatMessageSource _chat;

		private readonly ChatLocalization _chatLocalization;

		private readonly ClanRankViewDescriptions _clanRankViewDescriptions;

		private readonly ClanConquestObjectTypeViewDescriptions _conquestObjectsViewDescriptions;

		private readonly SectorsViewDescription _conquestSectorViewDescriptions;

		private readonly INow _now;

		private ClanLogSlotDescription _lastLogSlot;

		public PostClanLogsInClanChatUpdater(ClanModel clanModel, GlobalScreenContent globalScreenContent, INow now)
		{
		}

		public void Update()
		{
		}

		private void IncIndex(ref int index)
		{
		}

		private int IndexOf(ClanLogSlotDescription slot)
		{
			return 0;
		}

		private ClanLogSlotDescription FromIndex(int index)
		{
			return null;
		}

		private void PrintLog(int index)
		{
		}

		private bool TryLogToMessage(ClanLogValue value, [TupleElementNames(new string[] { "publicId", "nickname", "message" })] out ValueTuple<long, string, string> result)
		{
			result = default(ValueTuple<long, string, string>);
			return false;
		}
	}
}
