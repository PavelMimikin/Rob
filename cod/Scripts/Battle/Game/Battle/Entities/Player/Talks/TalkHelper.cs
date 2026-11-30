using System.Collections.Generic;
using System.Diagnostics;
using Core;
using Game.Battle.BattleScreenContentDirectory.Localization;
using Game.Battle.Target;
using Game.Battle.Use;
using JetBrains.Annotations;
using Models.Models.BattleCharacter;
using Models.Models.VigilantNpc;
using Models.Models.WorldEntities;
using Models.References.Battle;
using TalkSystem.TalkSystem.Runtime;
using TalkSystem.TalkSystem.Runtime.Primitives;
using UnityEngine;
using UnityEngine.Localization;

namespace Game.Battle.Entities.Player.Talks
{
	public static class TalkHelper
	{
		public static void TalkAction(BattleModel battleModel, TalkViewDescriptions description, TalkDescription talkDescription, LocalizedString targetName, int entityId, TalkDialogSceneView talkDialogSceneView)
		{
		}

		public static bool ValidateTalkAction(BattleCharacterModel player, WorldEntitiesModel worldEntitiesModel, TalkViewDescriptions description, TargetAction action, UnavailableTargetActionsKeys unavailableKeys, TalkDescription talkDescription, LocalizedString talkInappropriateRole, [CanBeNull] VigilantNpcModel vigilantNpcModel)
		{
			return false;
		}

		[CanBeNull]
		private static LocalizedString GetAvailableForRoleDescription(UnavailableTargetActionsKeys unavailableKeys, List<IdentifiedProperty<PlayerRoleDescription>> talkRoles)
		{
			return null;
		}

		[Conditional("UNITY_EDITOR")]
		public static void OnDrawTalkCameraGizmos(GameObject camera)
		{
		}

		internal static bool IsNpcBuildingInAlarm(WorldEntitiesModel worldEntitiesModel, [CanBeNull] VigilantNpcModel vigilantNpcModel)
		{
			return false;
		}

		internal static bool IsTalkAvailable([CanBeNull] VigilantNpcModel model)
		{
			return false;
		}

		internal static void TriggerVariant(TalkInternalModel model, TalkDialogModel dialogModel, RuntimeNode node)
		{
		}

		internal static string GetIconHint(UseHintViewDescription description, IconHintEnum hint)
		{
			return null;
		}

		internal static void ManualSkipTalkPhrase(TalkInternalModel model, TalkDialogView view)
		{
		}

		internal static bool CanVariantInput(TalkInternalModel model, TalkDialogView view)
		{
			return false;
		}

		internal static float InverseLerp(long from, long to, long time)
		{
			return 0f;
		}
	}
}
