using System.Numerics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Framework.Replication.Enum;
using Models.Physics.Shapes.Compound;
using Models.References.Character;
using Models.References.Vehicle;

namespace Models.ReferencesProject.Vehicle
{
	public static class VehicleCollidersDescriptions
	{
		private static readonly Enum<VehicleCollidersDescription> _enum;

		public static VehicleCollidersDescription PoliceCar_1;

		public static VehicleCollidersDescription PoliceLonghornOutrider_1;

		public static VehicleCollidersDescription FukurouSpark_1;

		public static VehicleCollidersDescription FukurouTensa_1;

		public static VehicleCollidersDescription LonghornVan_1;

		public static VehicleCollidersDescription LonghornVan_2;

		public static VehicleCollidersDescription LonghornVan_3;

		public static VehicleCollidersDescription LonghornVan_4;

		public static VehicleCollidersDescription LonghornTitan_1;

		public static VehicleCollidersDescription LonghornTitan_2;

		public static VehicleCollidersDescription LonghornWild_1;

		public static VehicleCollidersDescription LonghornWild_2;

		public static VehicleCollidersDescription LonghornWild_3;

		public static VehicleCollidersDescription PoliceLonghornWild_1;

		public static VehicleCollidersDescription RoyalE_1;

		public static VehicleCollidersDescription RoyalJ_1;

		public static VehicleCollidersDescription BulettiSoltempra_1;

		public static VehicleCollidersDescription RomanovR8_1;

		public static ReadOnlyEnum<VehicleCollidersDescription> Enum
		{
			get
			{
				return null;
			}
		}

		public static VehicleCollidersDescription New(string id, TransformHitBoxDescription transformHitBoxDescription, CompoundShape collidersShapeRelativeToPivot, [In][IsReadOnly] ref Vector3 boundingBoxLocalPositionRelativeToPivot, [In][IsReadOnly] ref Vector3 boundingBoxSize)
		{
			return null;
		}
	}
}
