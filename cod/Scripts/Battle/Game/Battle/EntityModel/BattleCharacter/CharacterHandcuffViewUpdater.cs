using Content.ContentWrappers;
using Content.Disposable;
using Core;
using Core.Updater;
using Game.Battle.Entities.BattleCharacter.SoundHandling.Views;
using Game.Battle.EntityModel.BattleCharacter.Views;
using Models.Models.BattleCharacter;
using UnityEngine;

namespace Game.Battle.EntityModel.BattleCharacter
{
	public class CharacterHandcuffViewUpdater : LODUpdater
	{
		private readonly BattleCharacterModel _serverModel;

		private readonly CharacterClientModel _clientModel;

		private readonly PooledLoadedComponentContent<HandcuffView> _screenContentHandcuffView;

		private readonly Transform _viewWeaponParent;

		private readonly HandcuffEventView _handcuffEventView;

		private IDisposableContent<HandcuffView> _view;

		private IUpdater _updater;

		public CharacterHandcuffViewUpdater(BattleCharacterModel serverModel, CharacterClientModel clientModel, PooledLoadedComponentContent<HandcuffView> screenContentHandcuffView, Transform viewWeaponParent, IRegisterDisposable registerDisposable, HandcuffEventView handcuffEventView)
		{
		}

		protected override void InnerUpdate()
		{
		}

		protected override void InnerStart()
		{
		}

		protected override void InnerStop()
		{
		}

		private void Dispose()
		{
		}
	}
}
