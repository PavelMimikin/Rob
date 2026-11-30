using System.Numerics;
using System.Runtime.CompilerServices;
using Models.Utils.EnumItem;
using References.Attributes;

namespace Models.References.Cargo
{
	[BinarySerializable]
	public class LocationRandomCargoDescription : MyEnumItem
	{
		[CompilerGenerated]
		private readonly int _003CEntityId_003Ek__BackingField;

		[CompilerGenerated]
		private readonly Vector3 _003CPosition_003Ek__BackingField;

		[CompilerGenerated]
		private readonly Quaternion _003CRotation_003Ek__BackingField;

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

		public Quaternion Rotation
		{
			[CompilerGenerated]
			get
			{
				return _003CRotation_003Ek__BackingField;
			}
		}

		public LocationRandomCargoDescription(string id, int index, int entityId, Vector3 position, Quaternion rotation)
			: base(null, 0)
		{
		}

		public static LocationRandomCargoDescription New(string id, int index, int entityId, Vector3 position, Quaternion rotation)
		{
			return null;
		}
	}
}
