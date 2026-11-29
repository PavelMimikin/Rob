using Game.Battle.EntityModel.BattleCharacter.Hit;
using Models.References.Weapon;
using UnityEngine;

namespace Game.Battle;

public class CharactersShotsModel : TickListDataModel<(Vector3 startPos, Vector3 direction, Vector3 endPosition, WeaponDescription weaponDescription)>
{
}
