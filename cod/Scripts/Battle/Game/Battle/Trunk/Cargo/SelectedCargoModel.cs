using Models.References.Cargo;
using UnityEngine;

namespace Game.Battle.Trunk.Cargo
{
	public class SelectedCargoModel
	{
		public CargoDescription Cargo { get; private set; }

		public Vector2 Size { get; private set; }

		public void SetCargo(CargoDescription cargo, Vector2 size)
		{
		}

		public void Clear()
		{
		}
	}
}
