using System.Numerics;
using Models.References.Weapon;

namespace Game.Battle.EntityModel.BattleCharacter.Hit;

public class BattleCharacterHitsModel : TickListDataModel<(Vector3 Position, Vector3 Normal, WeaponDescription Weapon, int ContactHitType, byte ContactSurfaceType, int sourceId)>
{
}
