using AK.Wwise;
using Core.Updater;
using Game.Battle.EntityModel.BattleCharacter;
using Models.Models.PrimitiveModel;
using Models.References.Battle;
using UnityEngine;

namespace Game.Battle
{
	public class PoliceAttentionSoundUpdater : IUpdater
	{
		private readonly IBattleEntitiesModel _battleEntitiesModel;

		private readonly IPrimitiveModel<PlayerRoleDescription> _roleModel;

		private readonly GameObject _soundEmitter;

		private readonly Event _attentionSound;

		private int _wantedPoints;

		private float _starTime;

		public PoliceAttentionSoundUpdater(IBattleEntitiesModel battleEntitiesModel, IPrimitiveModel<PlayerRoleDescription> roleModel, GameObject soundEmitter, BattleCharacterViewDescription battleCharacterViewDescription)
		{
		}

		public void Update()
		{
		}
	}
}
