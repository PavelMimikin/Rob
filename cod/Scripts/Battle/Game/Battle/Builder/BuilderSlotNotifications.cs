using System;
using Game.Global.Localization;
using Game.Global.ModalDialog;
using Game.Global.PlayerPrefsFile;
using UI;
using UnityEngine.Localization;

namespace Game.Battle.Builder
{
	public static class BuilderSlotNotifications
	{
		public static bool TryShowModalOnMoveOrSwap(BuilderSlotModel slotModel, ModalDialogModel modalDialogModel, InputActions inputActions, LocalizationKeys localizationKeys, GlobalLocalizationKeys globalLocalization, PlayerPrefsModel playerPrefsModel, bool isMove, Action acceptAction)
		{
			return false;
		}

		private static Text GetDescription(BuilderSlotModel slotModel, LocalizationKeys localizationKeys, bool isMove)
		{
			return null;
		}

		public static bool IsBlocked(BuilderSlotModel slotModel, LocalizationKeys localizationKeys, long now, out LocalizedString notification)
		{
			notification = null;
			return false;
		}

		public static bool IsBlockedBySlotCooldown(BuilderSlotModel slotModel, LocalizationKeys localizationKeys, long now, out LocalizedString notification)
		{
			notification = null;
			return false;
		}

		public static bool IsBlockedByObjectsInside(BuilderSlotModel slotModel, LocalizationKeys localizationKeys, long now, out LocalizedString notification)
		{
			notification = null;
			return false;
		}
	}
}
