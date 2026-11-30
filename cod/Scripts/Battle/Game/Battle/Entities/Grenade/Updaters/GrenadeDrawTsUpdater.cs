using System.Collections.Generic;
using ClientCore.Time;
using Core.Pool;
using Core.Updater;
using Game.Battle.Entities.Grenade.Models;
using Game.Battle.EntityModel.BattleCharacter.Views;
using Models.Models.CharacterSlotsModel;
using Models.Models.Grenade;
using Models.Models.GrenadeOwner;
using Models.References.Grenade;

namespace Game.Battle.Entities.Grenade.Updaters
{
	public class GrenadeDrawTsUpdater : UpdaterPoolItem, IUpdater
	{
		private GrenadeDrawTsModel _drawTsModel;

		private TimeModel _time;

		private GrenadeViewDescriptions _grenadeViewDescriptions;

		private GrenadeDescription _description;

		private IReadOnlyDictionary<int, BattleCharacterEntityView> _characterEntityViews;

		private GrenadeOwnerModel _grenadeOwner;

		private ICharacterSlotsModel _characterSlotsModel;

		private long _startTs;

		private long _operativeDelayedDrawStartTs;

		public GrenadeDrawTsUpdater Init(GrenadeDrawTsModel drawTsModel, TimeModel time, GrenadeModel grenade, GrenadeViewDescriptions grenadeViewDescriptions, IReadOnlyDictionary<int, BattleCharacterEntityView> characterEntityViews, ICharacterSlotsModel characterSlotsModel)
		{
			return null;
		}

		protected override void Dispose()
		{
		}

		protected override void OnUpdate()
		{
		}

		void IUpdater.Update()
		{
		}
	}
}
