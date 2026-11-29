using Content.Disposable;
using Game.Battle.Entities.BattleCharacter.Shoot;
using Game.Battle.EntityModel.BattleCharacter.Weapon;
using Game.Battle.Equipment.Weapon;
using IK;
using UnityEngine;

namespace Game.Battle.Entities.BattleCharacter.Weapon.Models;

public class SelectedWeaponModel
{
	public WeaponViewDescription WeaponViewDescription { get; set; }

	public ParticleSystem MuzzleFlashVFX { get; set; }

	public ParticleSystem MuzzleSparkVFX { get; set; }

	public IDisposableContent<ParticleSystem> DropShell { get; set; }

	public ParticleSystem ShotSmoke { get; set; }

	public bool IsDisposed { get; set; }

	public CharacterWeaponView CharacterWeaponView { get; set; }

	public CharacterWeaponView CharacterWeaponFirstPersonOpticsView { get; set; }

	public bool PlayIdle { get; set; }

	public BattleCharacterBurstingModel BattleCharacterBurstingModel { get; }

	public ShuffleContainer<AnimationIKClip> ShotAnimations { get; set; }

	public bool HasSelectedWeapon => false;

	public void Clear()
	{
	}
}
