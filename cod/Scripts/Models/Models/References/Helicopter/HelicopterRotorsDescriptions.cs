using System.Numerics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Framework.Replication.Enum;

namespace Models.References.Helicopter
{
	public static class HelicopterRotorsDescriptions
	{
		private static readonly Enum<HelicopterRotorsDescription> _enum;

		[CompilerGenerated]
		private static readonly HelicopterRotorsDescription _003CRomanovR8_1_003Ek__BackingField;

		public static ReadOnlyEnum<HelicopterRotorsDescription> Enum
		{
			get
			{
				return null;
			}
		}

		public static HelicopterRotorsDescription RomanovR8_1
		{
			[CompilerGenerated]
			get
			{
				return _003CRomanovR8_1_003Ek__BackingField;
			}
		}

		public static HelicopterRotorsDescription New(string id, [In][IsReadOnly] ref Vector3 mainRotorLocalPositionRelativeToPivot)
		{
			return null;
		}
	}
}
