using System;
using System.Collections.Generic;
using Models.Models.BattleCharacter;
using UnityEngine;

namespace Utils.PlayerSkeletonDebugRenderer
{
	public class PlayerSkeletonDebugRendererComponent : MonoBehaviour
	{
		public bool DrawSkeletons;

		private readonly IPlayerSkeletonDebugRenderer _playerSkeletonDebugRenderer;

		private Func<IEnumerable<BattleCharacterModel>> _getBattleCharacters;

		public void Init(Func<IEnumerable<BattleCharacterModel>> getBattleCharacters)
		{
		}
	}
}
