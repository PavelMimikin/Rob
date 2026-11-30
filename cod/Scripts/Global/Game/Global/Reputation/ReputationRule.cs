using System;
using System.Collections.Generic;
using Content.ContentWrappers;
using Game.Common;
using Game.Global.PlayerPrefsFile;
using Game.Global.SkinCenter;
using Game.Global.SkinCenter.ViewDescriptions.Character;
using Models.References.Character.Customizer;
using Models.References.GlobalProgression;
using Models.References.Inventory;
using Models.References.Tattoo;
using UnityEngine;

namespace Game.Global.Reputation
{
	public static class ReputationRule
	{
		public static void GetAwardOnInitialize(ReputationDialogModel dialogModel, SkinCenterModel skinCenterModel, out int awardSetIndex, out ImprisonmentAwardItemDescription itemDescription)
		{
			awardSetIndex = default(int);
			itemDescription = null;
		}

		public static ImprisonmentAwardItemDescription GetRewardToUnlockTutorial()
		{
			return null;
		}

		public static ValueTuple<ILoadedContent<Sprite>, RarityItem> GetAwardItemInfo(ImprisonmentAwardItemDescription description, CharacterSexDescription sexData, GlobalScreenContent globalScreenContent, CustomizerViewDescription customizerViewDescription)
		{
			return default(ValueTuple<ILoadedContent<Sprite>, RarityItem>);
		}

		public static IconType GetAwardItemState(ImprisonmentAwardItemDescription itemDescription)
		{
			return IconType.Tattoo;
		}

		public static ImprisonmentAwardItemDescription GetFirstAwardItemDescription(int awardSetIndex, CharacterSexDescription characterSex)
		{
			return null;
		}

		public static ImprisonmentAwardItemDescription GetFinalAwardItemDescription(int awardSetIndex, CharacterSexDescription characterSex)
		{
			return null;
		}

		public static bool IsSuitableSkin(ImprisonmentAwardItemDescription description, CharacterSexDescription characterSex)
		{
			return false;
		}

		public static bool HasUnseenActiveImprisonmentAward(int imprisonmentYears, CharacterSexDescription characterSex, PlayerPrefsModel playerPrefsModel)
		{
			return false;
		}

		public static ValueTuple<int, int, ImprisonmentAwardItemDescription, bool> GetNewAwardSet(SkinCenterModel skinCenterModel, IReadOnlyList<ImprisonmentAwardItemDescription> predictedClaimedItems = null)
		{
			return default(ValueTuple<int, int, ImprisonmentAwardItemDescription, bool>);
		}

		public static ValueTuple<int, int, ImprisonmentAwardItemDescription, bool> GetNewTattooAwardSet(SkinCenterModel skinCenterModel, IReadOnlyList<ImprisonmentAwardItemDescription> predictedClaimedItems = null)
		{
			return default(ValueTuple<int, int, ImprisonmentAwardItemDescription, bool>);
		}

		public static int GetRequiredImprisonmentYears(TattooDescription tattooDescription, int sectionIndex)
		{
			return 0;
		}

		public static bool TryFindAwardSet(string startItemId, out int awardSetIndex, out int sectionIndex, out ImprisonmentAwardItemDescription itemDescription)
		{
			awardSetIndex = default(int);
			sectionIndex = default(int);
			itemDescription = null;
			return false;
		}

		public static bool TryGetBodySkinByCharacterSex(int awardSetIndex, int sectionIndex, CharacterSexDescription characterSex, out ImprisonmentAwardItemDescription itemDescription)
		{
			itemDescription = null;
			return false;
		}

		public static bool TryGetAwardTattooDescription(ImprisonmentAwardItemDescription itemDescription, out TattooDescription tattooDescription)
		{
			tattooDescription = null;
			return false;
		}

		public static bool IsOwnerAwardItem(ImprisonmentAwardItemDescription itemDescription, SkinCenterModel skinCenterModel, TattooDescription tattooDescription, IReadOnlyList<ImprisonmentAwardItemDescription> predictedClaimedItems = null)
		{
			return false;
		}

		public static ValueTuple<int, int, int> GetReputationItemIndexes(ImprisonmentAwardItemDescription targetDescription)
		{
			return default(ValueTuple<int, int, int>);
		}

		public static void SetIsNewReputationItem(ImprisonmentAwardItemDescription description, ReputationPrefsData data)
		{
		}

		public static bool IsNewReputationItem(ImprisonmentAwardItemDescription description, ReputationPrefsData data)
		{
			return false;
		}

		public static bool TryGetNewTattooAwardSetIndexes(CharacterSexDescription characterSex, SkinCenterModel skinCenterModel, out int awardSetIndex, out int sectionIndex, out int descriptionIndex, out ImprisonmentAwardItemDescription itemDescription, IReadOnlyList<ImprisonmentAwardItemDescription> predictedClaimedItems = null)
		{
			awardSetIndex = default(int);
			sectionIndex = default(int);
			descriptionIndex = default(int);
			itemDescription = null;
			return false;
		}

		public static bool TryGetNextTattooAwardSetIndexes(CharacterSexDescription characterSex, SkinCenterModel skinCenterModel, out int awardSetIndex, out int sectionIndex, out int descriptionIndex, out ImprisonmentAwardItemDescription itemDescription)
		{
			awardSetIndex = default(int);
			sectionIndex = default(int);
			descriptionIndex = default(int);
			itemDescription = null;
			return false;
		}
	}
}
