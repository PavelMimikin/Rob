using UnityEngine;

namespace Game.Battle.Entities.Player.BattleAssistance
{
	public class AutoAimViewDescription : ScriptableObject
	{
		[field: SerializeField]
		public float ExitDelayWithActiveAutoFire { get; private set; }
	}
}
