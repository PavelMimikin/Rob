using System.Numerics;
using System.Runtime.CompilerServices;
using Models.Data;
using Models.Models.BuildingCargoModel;
using Models.References.Cargo;

namespace Models.Models.BuildingRandomCargo
{
	public class BuildingRandomCargoModel : IBuildingCargoModel
	{
		private readonly RandomCargoData _data;

		[CompilerGenerated]
		private readonly LocationRandomCargoDescription _003CDescription_003Ek__BackingField;

		public LocationRandomCargoDescription Description
		{
			[CompilerGenerated]
			get
			{
				return _003CDescription_003Ek__BackingField;
			}
		}

		public bool CanTake
		{
			get
			{
				return false;
			}
		}

		public CargoDescription Cargo
		{
			get
			{
				return null;
			}
		}

		public Vector3 Position
		{
			get
			{
				return default(Vector3);
			}
		}

		public BuildingRandomCargoModel(RandomCargoData data, LocationRandomCargoDescription description)
		{
		}

		public void Take()
		{
		}

		public void SetCargo(CargoDescription cargo)
		{
		}
	}
}
