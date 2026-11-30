using System.Numerics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Models.Utils.EnumItem;
using References.Attributes;

namespace Models.References.Vehicle.Water
{
	[BinarySerializable]
	public class VehicleDrownPointsDescription : MyEnumItem
	{
		[CompilerGenerated]
		private readonly Vector3 _003CDrownPointRelativeToPivot_003Ek__BackingField;

		public Vector3 DrownPointRelativeToPivot
		{
			[CompilerGenerated]
			get
			{
				return _003CDrownPointRelativeToPivot_003Ek__BackingField;
			}
		}

		public VehicleDrownPointsDescription(string id, int index, [In][IsReadOnly] ref Vector3 drownPointRelativeToPivot)
			: base(null, 0)
		{
		}
	}
}
