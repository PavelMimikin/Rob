using System;
using Content.Disposable;
using Game.Battle.EntityModel.BattleCharacter.Views;
using Game.Battle.EntityModel.BattleCharacter.Weapon;

namespace Game.Battle;

public class BattleCharacterViewsBlock : IDisposable
{
	public IDisposableContent<BattleCharacterEntityView> CharacterView { get; }

	public IDisposableContent<CharacterWeaponView> WeaponView { get; }

	public BattleCharacterViewsBlock(IDisposableContent<BattleCharacterEntityView> characterView, IDisposableContent<CharacterWeaponView> weaponView)
	{
	}

	public void Dispose()
	{
	}
}
