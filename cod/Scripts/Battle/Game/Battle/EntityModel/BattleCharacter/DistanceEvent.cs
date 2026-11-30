using System;
using AK.Wwise;
using UnityEngine;

namespace Game.Battle.EntityModel.BattleCharacter
{
	[Serializable]
	public class DistanceEvent
	{
		[field: SerializeField]
		public float Distance { get; private set; }

		[field: SerializeField]
		public Event Event { get; private set; }
	}
}
