using System;
using Framework.Replication.EnumItem;
using Game.Global.SkinCenter.Context;
using Game.Global.SkinCenter.UI.Models;
using Game.Global.SkinCenter.View;
using Game.Global.SkinCenter.ViewDescriptions;
using Game.Global.UI.SkinCenter;
using Models.Models.ShopPacks;
using Models.References.ShopPack;
using UnityEngine;
using UnityEngine.UI;

namespace Game.Global.SkinCenter.UI
{
	public static class SkinCenterShopPacksExtensions
	{
		private static readonly Vector3[] _worldCorners;

		public static bool IsFeatured(this SkinCenterShopPacksModel model, ShopPackDescription description)
		{
			return false;
		}

		public static int GetCryptoCoinsPrice(this SkinCenterShopPacksModel model, ShopPackDescription description)
		{
			return 0;
		}

		public static long GetEndTs(this SkinCenterShopPacksModel model, ShopPackDescription description)
		{
			return 0L;
		}

		public static bool HasActiveTimer(this ShopPackDescription description)
		{
			return false;
		}

		public static bool IsPurchased(this ShopPackDescription description, ShopPackOwnershipModel ownership)
		{
			return false;
		}

		public static bool CanDisplaySkin(this SkinCenterShopPacksModel model, IEnumItem skin, bool isOwned, out bool needPack)
		{
			needPack = default(bool);
			return false;
		}

		public static bool IsPackSkin(this ITemporaryIdentified model, string id)
		{
			return false;
		}

		public static bool TryGetAvailablePack(this SkinCenterShopPacksModel model, IEnumItem skin, out ShopPackDescription pack)
		{
			pack = null;
			return false;
		}

		public static ShopPackTimerState GetTimerState(this SkinCenterShopPacksViewDescriptions viewDescriptions, long endTs, long now)
		{
			return ShopPackTimerState.Normal;
		}

		public static TimeSpan GetTimeLeft(long endTs, long now)
		{
			return default(TimeSpan);
		}

		public static Vector2 GetPackPreviewItemSize(this ISkinCenterItemContext context, SkinCenterShopPacksViewDescriptions viewDescriptions)
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0008: Unknown result type (might be due to invalid IL or missing references)
			return default(Vector2);
		}

		public static bool IsRectanglePackPreviewItem(this ISkinCenterItemContext context)
		{
			return false;
		}

		public static void SetScrollContentWidth(ScrollRect scrollRect, Transform itemsContainer)
		{
		}

		public static void SetScrollContentSize(ScrollRect scrollRect, Transform itemsContainer, Vector2 size)
		{
		}

		public static void ResetScrollPosition(ScrollRect scrollRect)
		{
		}

		public static void AlignScrollContent(ScrollRect scrollRect)
		{
		}

		public static void AlignScrollContent(ScrollRect scrollRect, Transform itemsContainer, int selectedIndex, float padding)
		{
		}

		private static float GetSelectedItemScrollPosition(RectTransform content, Transform itemsContainer, int selectedIndex, float viewportWidth, float padding)
		{
			return 0f;
		}
	}
}
