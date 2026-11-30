using Models.References.Weapon;

namespace Models.Models.WeaponModel
{
	public interface IWeaponModel
	{
		bool HasValue { get; }

		WeaponDescription Value { get; }
	}
}
