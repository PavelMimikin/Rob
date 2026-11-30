using Game.Global.SkinCenter.ViewDescriptions.Base;
using Models.References.Weapon;
using UnityEngine;

namespace Game.Global.SkinCenter.ViewDescriptions
{
	[CreateAssetMenu(fileName = "WeaponSkinViewDescriptions", menuName = "ScriptableObjects/ViewDescription/Customizer/WeaponSkinViewDescriptions")]
	public class WeaponSkinViewDescriptions : SkinCenterCellViewDescriptions<WeaponSkinDescription, WeaponSkinViewDescription>
	{
	}
}
