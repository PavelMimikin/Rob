using System.Numerics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Models.Utils.EnumItem;
using References.Attributes;

namespace Models.References.Helicopter
{
	[BinarySerializable]
	public class HelicopterRotorsDescription : MyEnumItem
	{
		[CompilerGenerated]
		private readonly Vector3 _003CMainRotorLocalPositionRelativeToPivot_003Ek__BackingField;

		public Vector3 MainRotorLocalPositionRelativeToPivot
		{
			[CompilerGenerated]
			get
			{
				return _003CMainRotorLocalPositionRelativeToPivot_003Ek__BackingField;
			}
		}

		public HelicopterRotorsDescription(string id, int index, [In][IsReadOnly] ref Vector3 mainRotorLocalPositionRelativeToPivot)
			: base(null, 0)
		{
		}
	}
}
