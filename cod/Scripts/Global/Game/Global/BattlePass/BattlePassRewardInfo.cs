using System;
using System.Collections.Generic;
using Game.Common;
using Game.Global.UI;
using Models.Models.BattlePass;
using Models.References.BattlePass;
using Models.References.Character.Customizer;
using Models.References.Inventory;
using UnityEngine;
using UnityEngine.Localization;

namespace Game.Global.BattlePass
{
	public class BattlePassRewardInfo
	{
		private readonly BattlePassModel _battlePassModel;

		private readonly BattlePassAwardsModel _battlePassAwards;

		private readonly Func<int> _getPoints;

		private readonly Func<CharacterSexDescription> _getSex;

		private readonly GlobalScreenContent _globalScreenContent;

		private readonly Dictionary<BattlePassRewardId, Sprite> _icons;

		private BattlePassDescription _iconsBattlePass;

		private CharacterSexDescription _iconsSex;

		private BattlePassDescription _spentBattlePass;

		private int _spentObtainedCount;

		private int _spent;

		public BattlePassRewardInfo(BattlePassModel battlePassModel, BattlePassAwardsModel battlePassAwards, Func<int> getPoints, Func<CharacterSexDescription> getSex, GlobalScreenContent globalScreenContent)
		{
		}

		public int GetPoints()
		{
			return 0;
		}

		public CharacterSexDescription GetSex()
		{
			return null;
		}

		public int GetSpent(BattlePassDescription battlePass)
		{
			return 0;
		}

		public bool IsPageUnlocked(BattlePassDescription battlePass, int pageIndex)
		{
			return false;
		}

		public BattlePassRewardView.SizeState GetSize(BattlePassDescription battlePass, BattlePassRewardId reward)
		{
			return BattlePassRewardView.SizeState.Size1x1;
		}

		public BattlePassRewardView.IconFitState GetIconFit(BattlePassDescription battlePass, BattlePassRewardId reward)
		{
			return BattlePassRewardView.IconFitState.Native;
		}

		public RarityItem GetRarity(BattlePassDescription battlePass, BattlePassRewardId reward)
		{
			return RarityItem.NoRare;
		}

		public int GetAmount(BattlePassDescription battlePass, BattlePassRewardId reward)
		{
			return 0;
		}

		public Sprite GetIcon(BattlePassDescription battlePass, BattlePassRewardId reward)
		{
			return null;
		}

		private Sprite FindIcon(BattlePassDescription battlePass, BattlePassRewardId reward, CharacterSexDescription sex)
		{
			return null;
		}

		public LocalizedString GetName(BattlePassDescription battlePass, BattlePassRewardId reward)
		{
			return null;
		}

		public bool TryGetDescription(BattlePassDescription battlePass, BattlePassRewardId reward, out LocalizedString description)
		{
			description = null;
			return false;
		}

		public bool HasPrice(BattlePassRewardId reward)
		{
			return false;
		}

		public int GetPrice(BattlePassDescription battlePass, BattlePassRewardId reward)
		{
			return 0;
		}

		public bool HasSkin(BattlePassDescription battlePass, BattlePassRewardId reward)
		{
			return false;
		}

		public bool IsObtained(BattlePassDescription battlePass, BattlePassRewardId reward)
		{
			return false;
		}

		public int GetObtainedVersion(BattlePassDescription battlePass)
		{
			return 0;
		}

		public BattlePassRewardView.RewardState GetState(BattlePassDescription battlePass, BattlePassRewardId reward)
		{
			return BattlePassRewardView.RewardState.Available;
		}

		public BattlePassRewardRestriction GetRestriction(BattlePassDescription battlePass, BattlePassRewardId reward, bool canBuyItemRewards)
		{
			return BattlePassRewardRestriction.None;
		}

		public bool IsLocked(BattlePassDescription battlePass, BattlePassRewardId reward)
		{
			return false;
		}

		public ITooltipContext GetTooltipContext(BattlePassDescription battlePass, BattlePassRewardId reward)
		{
			return null;
		}

		private ITooltipContext GetFreeTooltipContext(BattlePassFreeRewardDescription reward)
		{
			return null;
		}

		private ITooltipContext GetRandomItemTooltipContext(BattlePassRandomItemDescription randomItem)
		{
			return null;
		}

		private ITooltipContext GetPremiumTooltipContext(BattlePassPremiumRewardDescription reward)
		{
			return null;
		}

		private static BattlePassPremiumRewardDescription GetPremiumReward(BattlePassDescription battlePass, BattlePassRewardId reward)
		{
			return null;
		}
	}
}
