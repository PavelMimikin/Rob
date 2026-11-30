using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Game.Battle.Entities.BattleCharacter;
using Game.Battle.Entities.Player.Models;
using Game.Battle.EntityModel.BattleCharacter.Views;
using Game.Battle.Target;
using Game.Global;
using Game.Global.Notification;
using Game.Shared.Models;
using UnityEngine;
using UnityEngine.Localization;

namespace Game.Battle.Interaction.Custom
{
	public class CustomInteractionTargetActions
	{
		private readonly CustomInteractionView _view;

		private readonly IBattleEntitiesModel _battleEntitiesModel;

		private readonly IReadOnlyDictionary<int, BattleCharacterEntityView> _characterEntityViews;

		private readonly CharacterSexesViewDescription _sexesViewDescription;

		private readonly PersonalNotificationModel _personalNotificationModel;

		private readonly GlobalUISoundModel _uiSoundModel;

		private readonly long _cooldownDuration;

		[CompilerGenerated]
		private readonly TargetAction _003CInteract_003Ek__BackingField;

		[CompilerGenerated]
		private readonly ClientCooldownModel _003CCooldownModel_003Ek__BackingField;

		public TargetAction Interact
		{
			[CompilerGenerated]
			get
			{
				return _003CInteract_003Ek__BackingField;
			}
		}

		public ClientCooldownModel CooldownModel
		{
			[CompilerGenerated]
			get
			{
				return _003CCooldownModel_003Ek__BackingField;
			}
		}

		public CustomInteractionTargetActions(CustomInteractionView view, GlobalModel globalModel, BattleModel battleModel, TargetPriorityViewDescription targetPriorityViewDescription, CharacterSexesViewDescription sexesViewDescription, IReadOnlyDictionary<int, BattleCharacterEntityView> characterEntityViews)
		{
		}

		private void OnInteract()
		{
		}

		private void PostInteractSound()
		{
		}

		private bool TryGetInteractSoundEmitter(int playerId, out GameObject emitter)
		{
			emitter = null;
			return false;
		}

		private void Unavailable(LocalizedString invalidNotification, PersonalNotificationActionIds id)
		{
		}
	}
}
