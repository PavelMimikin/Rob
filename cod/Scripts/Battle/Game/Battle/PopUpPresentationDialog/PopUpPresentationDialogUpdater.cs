using Core;
using Core.Updater;
using Game.Global;
using Inputs;
using UnityEngine;
using UnityEngine.Localization;

namespace Game.Battle.PopUpPresentationDialog
{
	public class PopUpPresentationDialogUpdater : IUpdater
	{
		private readonly IUpdater _updater;

		public PopUpPresentationDialogUpdater(GlobalModel globalModel, BattleModel battleModel, RectTransform dialogContainer, BattleScreenContent battleScreenContent, InputHandlersManager inputHandlersManager, InputActions inputActions, IRegisterDisposable registerDisposable)
		{
		}

		private static LocalizedString GetTitle(PresentedObject presentedObject, BattleScreenContent battleScreenContent)
		{
			return null;
		}

		private static Sprite GetIcon(PresentedObject presentedObject, BattleScreenContent battleScreenContent)
		{
			return null;
		}

		public void Update()
		{
		}
	}
}
