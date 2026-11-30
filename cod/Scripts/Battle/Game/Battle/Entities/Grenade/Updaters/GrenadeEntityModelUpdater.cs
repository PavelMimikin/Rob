using System.Collections.Generic;
using ClientCore.Time;
using Core;
using Core.Pool;
using Core.Updater;
using Game.Battle.Entities.Grenade.Models;
using Game.Battle.EntityModel.BattleCharacter.Views;
using Models.Models.HitBoxes;
using Models.Models.Raycast;

namespace Game.Battle.Entities.Grenade.Updaters
{
	public class GrenadeEntityModelUpdater : UpdaterPoolItem, IUpdater
	{
		private readonly List<IUpdater> _updaters;

		public GrenadeEntityModelUpdater Init(GrenadeEntityModel entityModel, TimeModel time, BattleModel battleModel, HitBoxesModel hitBoxesModel, RaycastModel raycastModel, GrenadeViewDescriptions grenadeViewDescriptions, IReadOnlyDictionary<int, BattleCharacterEntityView> characterViews, UpdaterPool updaterPool, RegisterDisposable registerDisposable)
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
