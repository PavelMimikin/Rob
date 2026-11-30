using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Game.Global.BattlePass;
using Game.Global.SkinCenter.UI.Models;
using Game.Global.UI.Tooltip;
using Game.Shared.Models.Screens;
using Inputs;
using Models.Models.CustomizationModel;
using Models.References.Character.Customizer;
using UnityEngine;

namespace Game.Global.UI.SkinCenter
{
	public class SkinCenterDialogModel : ScreenModel, ISexModel
	{
		[CompilerGenerated]
		private readonly SkinCenterSceneModel _003CSkinCenterSceneModel_003Ek__BackingField;

		[TupleElementNames(new string[] { "sizeDelta", "normalizedPosition" })]
		[CompilerGenerated]
		private readonly Dictionary<SkinCenterTab, ValueTuple<Vector2, float>> _003CCachedScrollWithStickyHeadersNormalizedPositions_003Ek__BackingField;

		[TupleElementNames(new string[] { "sizeDelta", "normalizedPosition" })]
		[CompilerGenerated]
		private readonly Dictionary<SkinCenterTab, ValueTuple<Vector2, float>> _003CCachedSlicedScrollNormalizedPositions_003Ek__BackingField;

		[CompilerGenerated]
		private readonly SkinCenterConfirmModel _003CConfirmModel_003Ek__BackingField;

		[CompilerGenerated]
		private readonly SkinCenterBreadcrumbModel _003CBreadcrumbModel_003Ek__BackingField;

		[CompilerGenerated]
		private readonly SkinCenterContextsModel _003CContextsModel_003Ek__BackingField;

		[CompilerGenerated]
		private readonly BattlePassRewardsModel _003CBattlePassRewardsModel_003Ek__BackingField;

		[CompilerGenerated]
		private readonly TooltipModel _003CTooltipModel_003Ek__BackingField;

		public Action OnConfirmAction { get; set; }

		public SkinCenterTab CurrentTab { get; set; }

		public bool IsItemPreview
		{
			get
			{
				return false;
			}
		}

		public CharacterSexDescription CharacterSex
		{
			get
			{
				return null;
			}
		}

		CharacterSexDescription ISexModel.Sex
		{
			get
			{
				return null;
			}
		}

		public string ReputationId { get; set; }

		public SkinCenterSceneModel SkinCenterSceneModel
		{
			[CompilerGenerated]
			get
			{
				return _003CSkinCenterSceneModel_003Ek__BackingField;
			}
		}

		[TupleElementNames(new string[] { "sizeDelta", "normalizedPosition" })]
		public Dictionary<SkinCenterTab, ValueTuple<Vector2, float>> CachedScrollWithStickyHeadersNormalizedPositions
		{
			[CompilerGenerated]
			get
			{
				return _003CCachedScrollWithStickyHeadersNormalizedPositions_003Ek__BackingField;
			}
		}

		[TupleElementNames(new string[] { "sizeDelta", "normalizedPosition" })]
		public Dictionary<SkinCenterTab, ValueTuple<Vector2, float>> CachedSlicedScrollNormalizedPositions
		{
			[CompilerGenerated]
			get
			{
				return _003CCachedSlicedScrollNormalizedPositions_003Ek__BackingField;
			}
		}

		public SkinCenterConfirmModel ConfirmModel
		{
			[CompilerGenerated]
			get
			{
				return _003CConfirmModel_003Ek__BackingField;
			}
		}

		public SkinCenterBreadcrumbModel BreadcrumbModel
		{
			[CompilerGenerated]
			get
			{
				return _003CBreadcrumbModel_003Ek__BackingField;
			}
		}

		public SkinCenterContextsModel ContextsModel
		{
			[CompilerGenerated]
			get
			{
				return _003CContextsModel_003Ek__BackingField;
			}
		}

		public BattlePassRewardsModel BattlePassRewardsModel
		{
			[CompilerGenerated]
			get
			{
				return _003CBattlePassRewardsModel_003Ek__BackingField;
			}
		}

		public TooltipModel TooltipModel
		{
			[CompilerGenerated]
			get
			{
				return _003CTooltipModel_003Ek__BackingField;
			}
		}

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
}
