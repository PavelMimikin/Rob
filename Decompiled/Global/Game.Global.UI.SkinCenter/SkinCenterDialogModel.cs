using System;
using System.Collections.Generic;
using Game.Global.BattlePass;
using Game.Global.SkinCenter.UI.Models;
using Game.Global.UI.Tooltip;
using Game.Shared.Models.Screens;
using Inputs;
using Models.Models.CustomizationModel;
using Models.References.Character.Customizer;
using UnityEngine;

namespace Game.Global.UI.SkinCenter;

public class SkinCenterDialogModel : ScreenModel, ISexModel
{
	public Action OnConfirmAction { get; set; }

	public SkinCenterTab CurrentTab { get; set; }

	public bool IsItemPreview => false;

	public CharacterSexDescription CharacterSex => null;

	CharacterSexDescription ISexModel.Sex => null;

	public string ReputationId { get; set; }

	public SkinCenterSceneModel SkinCenterSceneModel { get; }

	public Dictionary<SkinCenterTab, (Vector2 sizeDelta, float normalizedPosition)> CachedScrollWithStickyHeadersNormalizedPositions { get; }

	public Dictionary<SkinCenterTab, (Vector2 sizeDelta, float normalizedPosition)> CachedSlicedScrollNormalizedPositions { get; }

	public SkinCenterConfirmModel ConfirmModel { get; }

	public SkinCenterBreadcrumbModel BreadcrumbModel { get; }

	public SkinCenterContextsModel ContextsModel { get; }

	public BattlePassRewardsModel BattlePassRewardsModel { get; }

	public TooltipModel TooltipModel { get; }

	public SkinCenterTab RequestingTab { get; private set; }

	public string RequestingItemId { get; private set; }

	public void Open(DeviceId deviceId, long now, bool isInRegion)
	{
	}

	public void OpenByCharacter(CharacterSexDescription sex)
	{
	}

	public void OpenByTab(SkinCenterNavigationTabs tab)
	{
	}

	public void OpenByItem(SkinCenterTab tab, string id)
	{
	}

	public void RequestToChangeTab(SkinCenterTab tab)
	{
	}

	public void RequestToChangeTab(SkinCenterTab tab, string itemId)
	{
	}

	public void ResolveRequestingTab()
	{
	}

	public void ApplyRequestingItem()
	{
	}

	public void RejectRequestingTab()
	{
	}

	private static SkinCenterNavigationTabs GetDefaultTab(DeviceId deviceId, long now, bool isInRegion)
	{
		return SkinCenterNavigationTabs.Offers;
	}
}
