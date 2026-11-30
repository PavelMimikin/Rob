using Content;
using Content.Disposable;
using Core;
using Core.Updater;
using Game.Battle.EntityModel.BattleCharacter.Views;
using UnityEngine;

namespace Game.Battle.Entities.BattleCharacter.Weapon
{
	public class CharacterShowGlassBreakerUpdater : IUpdater
	{
		private readonly AnimationStateAssistant _animationStateAssistant;

		private readonly IComponentInstantiateContent<Transform> _glassBreakerTemplate;

		private readonly Transform _parent;

		private IDisposableContent<Transform> _glassBreaker;

		private bool _isVisible;

		public CharacterShowGlassBreakerUpdater(AnimationStateAssistant animationStateAssistant, BattleScreenContent battleScreenContent, BattleCharacterEntityView characterEntityView, IRegisterDisposable registerDisposable)
		{
		}

		public void Update()
		{
		}
	}
}
