using System.Numerics;
using Models.References.Cargo;

namespace Models.Models.BuildingCargoModel
{
	public interface IBuildingCargoModel
	{
		bool CanTake { get; }

		CargoDescription Cargo { get; }

		Vector3 Position { get; }

		void Take();
	}
}
