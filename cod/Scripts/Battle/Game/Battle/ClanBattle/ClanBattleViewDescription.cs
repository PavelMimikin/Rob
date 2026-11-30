using UnityEngine;

namespace Game.Battle.ClanBattle
{
	[CreateAssetMenu(fileName = "ClanBattleViewDescription", menuName = "ScriptableObjects/ViewDescription/ClanBattleViewDescription")]
	public class ClanBattleViewDescription : ScriptableObject
	{
		[field: Tooltip("Секунды до начала битвы, с которых пойдет их отображение в хаде")]
		[field: SerializeField]
		public float SecondsToShowCountdown { get; private set; }

		[field: SerializeField]
		public float FlagBattleZoneHeight { get; private set; }

		[field: SerializeField]
		public TeamGroupViewDescription Attacker { get; private set; }

		[field: SerializeField]
		public TeamGroupViewDescription Defender { get; private set; }
	}
}
