using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using ClientCore.Time;
using Core.Updater;
using Framework.Core.Collections;
using Game.Battle.Entities.Player.Camera;
using Game.Battle.Entities.Player.Models;
using Game.Battle.EntityModel.BattleCharacter.Hit;
using Models.Models.BattleCharacter;
using Models.Models.Damage;
using UnityEngine;

namespace Game.Battle.EntityModel.Player.Shoot
{
	public class PlayerDamageToCharacterPopupUpdater : IUpdater
	{
		private readonly ReadOnly.Dictionary<int, BattleCharacterModel> _battleCharacterModels;

		private readonly DamageModel _damageModel;

		private readonly TimeModel _time;

		private readonly PredictHitsModel _predictHitsModel;

		private readonly PopupDamageModel _popupDamageModel;

		private readonly BattleCameraModel _cameraModel;

		private long _lastTickIndex;

		public PlayerDamageToCharacterPopupUpdater(ReadOnly.Dictionary<int, BattleCharacterModel> battleCharacterModels, DamageModel damageModel, TimeModel time, PlayerClientModel clientModel, BattleCameraModel cameraModel)
		{
		}

		public void Update()
		{
		}

		private void AddPopup(BattleCharacterModel model, [In][IsReadOnly] ref Vector3 position, bool isBadPrediction, int damage, bool isHead, bool isArmor)
		{
		}
	}
}
