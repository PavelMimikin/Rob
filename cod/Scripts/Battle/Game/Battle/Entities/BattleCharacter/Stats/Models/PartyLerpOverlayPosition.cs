using UnityEngine;

namespace Game.Battle.Entities.BattleCharacter.Stats.Models
{
	public class PartyLerpOverlayPosition
	{
		public Vector3 Position { get; set; }

		public float Progress { get; set; }

		public bool NeedLerp { get; set; }
	}
}
