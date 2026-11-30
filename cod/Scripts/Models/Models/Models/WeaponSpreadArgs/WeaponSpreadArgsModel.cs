using System.Numerics;
using Models.References.Weapon;

namespace Models.Models.WeaponSpreadArgs
{
	public class WeaponSpreadArgsModel
	{
		public bool HasSpread { get; set; }

		public float Spread { get; set; }

		public WeaponStateSpread StateSpread { get; set; }

		public float ShotSpreadOffsetX { get; set; }

		public float ShotSpreadOffsetY { get; set; }

		public Vector3 ShotSpreadBasisX { get; set; }

		public Vector3 ShotSpreadBasisY { get; set; }

		public Vector3 ShotSpreadBasisZ { get; set; }

		public void ClearShotSpreadOffset()
		{
		}
	}
}
