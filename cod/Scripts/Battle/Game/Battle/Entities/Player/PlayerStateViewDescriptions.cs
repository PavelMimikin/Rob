using System.Collections.Generic;
using AK.Wwise;
using Models.Models.BattleCharacterStateModel;
using UnityEngine;

namespace Game.Battle.Entities.Player
{
	[CreateAssetMenu(fileName = "PlayerStateViewDescriptions", menuName = "ScriptableObjects/ViewDescription/PlayerStateViewDescriptions")]
	public class PlayerStateViewDescriptions : ScriptableObject, ISerializationCallbackReceiver
	{
		[SerializeField]
		private List<PlayerStateViewDescription> _playerStateViewDescriptions;

		private readonly Dictionary<BattleCharacterState, Switch> _switchByStateDict;

		public Switch this[BattleCharacterState battleCharacterState]
		{
			get
			{
				return null;
			}
		}

		public void OnBeforeSerialize()
		{
		}

		public void OnAfterDeserialize()
		{
		}
	}
}
