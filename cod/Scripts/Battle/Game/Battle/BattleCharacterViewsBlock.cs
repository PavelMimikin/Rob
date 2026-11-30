using System;
using System.Runtime.CompilerServices;
using Content.Disposable;
using Game.Battle.EntityModel.BattleCharacter.Views;
using Game.Battle.EntityModel.BattleCharacter.Weapon;

namespace Game.Battle
{
	public class BattleCharacterViewsBlock : IDisposable
	{
		[CompilerGenerated]
		private readonly IDisposableContent<BattleCharacterEntityView> _003CCharacterView_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IDisposableContent<CharacterWeaponView> _003CWeaponView_003Ek__BackingField;

		public IDisposableContent<BattleCharacterEntityView> CharacterView
		{
			[CompilerGenerated]
			get
			{
				return _003CCharacterView_003Ek__BackingField;
			}
		}

		public IDisposableContent<CharacterWeaponView> WeaponView
		{
			[CompilerGenerated]
			get
			{
				return _003CWeaponView_003Ek__BackingField;
			}
		}

		public BattleCharacterViewsBlock(IDisposableContent<BattleCharacterEntityView> characterView, IDisposableContent<CharacterWeaponView> weaponView)
		{
		}

		public void Dispose()
		{
		}
	}
}
