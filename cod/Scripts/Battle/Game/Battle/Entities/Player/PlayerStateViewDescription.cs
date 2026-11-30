using System;
using AK.Wwise;
using Models.Models.BattleCharacterStateModel;
using UnityEngine;

namespace Game.Battle.Entities.Player
{
	[Serializable]
	public class PlayerStateViewDescription
	{
		[field: SerializeField]
		public BattleCharacterState State { get; private set; }

		[field: SerializeField]
		public Switch StateSwitch { get; private set; }
	}
}
