using Framework.Core.Now;
using Game.Battle.EntityModel.BattleCharacter.Stats;
using Game.Global.Party;
using Models.Models.BattleCharacter;
using Models.References.Character;

namespace Game.Battle.Entities.BattleCharacter.Stats
{
	public static class CharacterStatusRules
	{
		private const float _yOffset = 0.1f;

		private const float _yOffsetInVehicle = -0.5f;

		public static CharacterStatus GetPartyMemberStatus(IMemberBattleDataModel characterInfo, bool hasBribeOffer, out long endTs)
		{
			endTs = default(long);
			return CharacterStatus.None;
		}

		public static CharacterStatus GetCharacterStatus(BattleCharacterModel model, out long endTs)
		{
			endTs = default(long);
			return CharacterStatus.None;
		}

		private static bool IsReviveEndsFirst(long reviveEndTs, bool isHandcuff, bool isArresting, long arrestEndTs)
		{
			return false;
		}

		public static long GetCharacterStatusDuration(CharacterStatus status)
		{
			return 0L;
		}

		public static void UpdateStatus(CharacterOverlayStatView view, CharacterStatus status, long duration, long endTs, INow now)
		{
		}

		public static float GetStatusOffset(CharacterStatus status, bool isKnockedOut, PhysicsCharacterConfig physicsCharacter, float crouch, bool isInVehicle)
		{
			return 0f;
		}
	}
}
