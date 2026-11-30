using System.Runtime.CompilerServices;
using Game.Battle.Inventory;
using Game.Battle.Target;
using Game.Global;
using Game.Global.Notification;
using Game.Shared.Models;
using Models.Prediction.BattleInput;
using Models.References;
using UnityEngine.Localization;

namespace Game.Battle.EntityModel.Plot.Builder
{
	public class BuilderPanelTargetActions : IPlotInteractiveActions
	{
		private readonly GlobalModel _globalModel;

		private readonly PersonalNotificationModel _personalNotificationModel;

		private readonly GlobalUISoundModel _uiSoundModel;

		private readonly InventoryDialogModel _dialogModel;

		private readonly int _plotId;

		private readonly CodexDescription _codex;

		private readonly int _planningBoardEntityId;

		private readonly BattleInputModel _battleInputModel;

		private readonly IBattleEntitiesModel _battleEntitiesModel;

		[CompilerGenerated]
		private readonly TargetAction _003CEvictAction_003Ek__BackingField;

		[CompilerGenerated]
		private readonly TargetAction _003CUseAction_003Ek__BackingField;

		public TargetAction EvictAction
		{
			[CompilerGenerated]
			get
			{
				return _003CEvictAction_003Ek__BackingField;
			}
		}

		public TargetAction UseAction
		{
			[CompilerGenerated]
			get
			{
				return _003CUseAction_003Ek__BackingField;
			}
		}

		public BuilderPanelTargetActions(GlobalModel globalModel, LocalizationKeys localizationKeys, TargetPriorityViewDescription targetPriorityViewDescription, InventoryDialogModel dialogModel, int plotId, CodexDescription codex, BattleInputModel battleInputModel, IBattleEntitiesModel battleEntitiesModel)
		{
		}

		private void Unavailable(LocalizedString invalidNotification, PersonalNotificationActionIds id = PersonalNotificationActionIds.None)
		{
		}

		private void OpenBuilder()
		{
		}

		private void SendEvictAction()
		{
		}

		private bool TryGetArchitectTableEntityId(out int entityId)
		{
			entityId = default(int);
			return false;
		}
	}
}
