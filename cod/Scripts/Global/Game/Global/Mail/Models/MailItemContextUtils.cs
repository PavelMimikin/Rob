using System.Collections.Generic;
using ColorTheme;
using Game.Common;
using Game.Global.Mail.Views;
using Game.Global.SkinCenter;
using Game.Global.SkinCenter.ViewDescriptions.Base;
using Game.Global.UI;
using Models.Models.Mail;
using Models.References.Inventory;
using UnityEngine;

namespace Game.Global.Mail.Models
{
	public static class MailItemContextUtils
	{
		public static List<MailItemContext> BuildCashContexts(this List<MailItemContext> contexts, MailModel mail, int listCapacity = int.MaxValue)
		{
			return null;
		}

		public static List<MailItemContext> BuildItemsContexts(this List<MailItemContext> contexts, MailModel mail, int listCapacity = int.MaxValue)
		{
			return null;
		}

		public static List<MailItemContext> BuildSkinsContexts(this List<MailItemContext> contexts, MailModel mail, int listCapacity = int.MaxValue)
		{
			return null;
		}

		public static Sprite GetIcon(this MailItemContext context, SkinCenterModel skinCenterModel, GlobalScreenContent globalScreenContent)
		{
			return null;
		}

		public static PaletteColor GetIconColor(this MailItemContext context, MailViewDescriptions mailViewDescriptions)
		{
			return null;
		}

		public static RarityItem GetRarity(this MailItemContext context, SkinCenterModel skinCenterModel, GlobalScreenContent globalScreenContent)
		{
			return RarityItem.NoRare;
		}

		public static ulong ComputeClaimedMask(this List<MailItemContext> contexts, SkinCenterModel skinCenterModel)
		{
			return 0uL;
		}

		public static bool GetIsClaimed(this MailItemContext context, SkinCenterModel skinCenterModel)
		{
			return false;
		}

		public static MailDialogItemView.SizeState GetItemSize(this MailItemContext context)
		{
			return MailDialogItemView.SizeState.Size1x1;
		}

		public static MailDialogItemView.IconSizeState GetIconSize(this MailItemContext context)
		{
			return MailDialogItemView.IconSizeState.Small;
		}

		public static ITooltipContext GetCurrencyTooltipContext(this MailItemContext context, GlobalScreenContent globalScreenContent)
		{
			return null;
		}

		public static ITooltipContext GetItemTooltipContext(this MailItemContext context, SkinCenterModel skinCenterModel, GlobalScreenContent globalScreenContent)
		{
			return null;
		}

		private static ITooltipContext BuildCashTooltipContext(GlobalScreenContent globalScreenContent)
		{
			return null;
		}

		private static ITooltipContext BuildCurrencyTooltipContext(MailCurrencyTooltipDescription tooltip, RarityItem rarity)
		{
			return null;
		}

		private static ITooltipContext BuildSkinTooltipContext(MailItemContext context, SkinCenterModel skinCenterModel, GlobalScreenContent globalScreenContent)
		{
			return null;
		}

		private static ISkinCenterCellViewDescription GetSkinCell(MailItemContext context, SkinCenterModel skinCenterModel, GlobalScreenContent globalScreenContent)
		{
			return null;
		}
	}
}
