using System;
using Core;
using Core.Pool;
using Core.Updater;
using Game.Battle.BattleScreenContentDirectory.Localization;
using Game.Common;
using Game.Global;
using Game.Shared;
using Inputs;
using Models.Models.BattleCharacter;
using Network.Connections;
using UnityEngine;

namespace Game.Battle.DeathDialog
{
	public class DeathDialogUpdater : IUpdater
	{
		private readonly IUpdater _updaters;

		public DeathDialogUpdater(BattleScreenContent battleScreenContent, GlobalScreenContent globalScreenContent, Transform dialogContainer, IRegisterDisposable registerDisposable, BattleModel battleModel, InputHandlersManager inputHandlersManager, NetworkStatusModel networkStatusModel, GlobalModel globalModel, InputActions inputActions, IRoomConnections roomConnections, UpdaterPool updaterPool)
		{
		}

		private static string GetNicknameWithTagAndId(GlobalNotificationKeys globalNotificationKeys, string clanTag, string name, long publicId)
		{
			return null;
		}

		private static string GetNicknameWithTag(GlobalNotificationKeys globalNotificationKeys, string clanTag, string name)
		{
			return null;
		}

		private static ReviveButtonModel[] GetButtonsModels(BattleModel battleModel, GlobalModel globalModel, InputActions inputActions, DeathScreenLocalizations localization, bool canRespawn)
		{
			return null;
		}

		private static ValueTuple<long, long, bool> GetAutoRespawnTs(DeathScreenModel.DeathType type, long cooldownEndTs, bool canRespawn, BattleCharacterModel player, DeathReasonViewDescriptions deathReasonViewDescriptions)
		{
			return default(ValueTuple<long, long, bool>);
		}

		private static long GetCooldownEndTs(DeathScreenModel.DeathType type, bool canRespawn, BattleCharacterModel player)
		{
			return 0L;
		}

		public void Update()
		{
		}
	}
}
