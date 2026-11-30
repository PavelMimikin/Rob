using System.Numerics;
using System.Runtime.CompilerServices;
using Framework.Replication.Data.Primitive;
using Models.Models.BuildingCargoModel;
using Models.References.Cargo;

namespace Models.Models.BuildingStaticCargo
{
	public class BuildingStaticCargoModel : IBuildingCargoModel
	{
		private readonly IPrimitiveData<bool> _isTaken;

		[CompilerGenerated]
		private readonly LocationStaticCargoDescription _003CDescription_003Ek__BackingField;

		public LocationStaticCargoDescription Description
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

		public BuildingStaticCargoModel(IPrimitiveData<bool> isTaken, LocationStaticCargoDescription description)
		{
		}

		public void Take()
		{
		}

		public void Reset()
		{
		}
	}
}
