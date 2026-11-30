using System;
using System.Numerics;
using System.Runtime.CompilerServices;
using Models.Utils.EnumItem;
using References.Attributes;

namespace Models.References.Cargo
{
	[BinarySerializable]
	public class LocationStaticCargoDescription : MyEnumItem
	{
		[CompilerGenerated]
		private readonly int _003CEntityId_003Ek__BackingField;

		[CompilerGenerated]
		private readonly Vector3 _003CPosition_003Ek__BackingField;

		[CompilerGenerated]
		private readonly Func<CargoDescription> _003CCargoDescriptionFunc_003Ek__BackingField;

		public int EntityId
		{
			[CompilerGenerated]
			get
			{
				return _003CEntityId_003Ek__BackingField;
			}
		}

		public Vector3 Position
		{
			[CompilerGenerated]
			get
			{
				return _003CPosition_003Ek__BackingField;
			}
		}

		public Func<CargoDescription> CargoDescriptionFunc
		{
			[CompilerGenerated]
			get
			{
				return _003CCargoDescriptionFunc_003Ek__BackingField;
			}
		}

		public CargoDescription CargoDescription
		{
			get
			{
				return null;
			}
		}

		public LocationStaticCargoDescription(string id, int index, int entityId, Vector3 position, Func<CargoDescription> cargoDescriptionFunc)
			: base(null, 0)
		{
		}

		public static LocationStaticCargoDescription New(string id, int index, int entityId, Vector3 position, CargoDescription cargoDescription)
		{
			return null;
		}
	}
}
