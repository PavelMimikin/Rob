using System;
using System.Runtime.CompilerServices;
using Models.Utils.EnumItem;
using References.Attributes;

namespace Models.References.Vehicle.Trunk
{
	[BinarySerializable]
	public class PoliceCarTrunkDescription : MyEnumItem
	{
		[CompilerGenerated]
		private readonly Func<CarTrunkDescription> _003CCarTrunkFunc_003Ek__BackingField;

		public Func<CarTrunkDescription> CarTrunkFunc
		{
			[CompilerGenerated]
			get
			{
				return _003CCarTrunkFunc_003Ek__BackingField;
			}
		}

		public CarTrunkDescription CarTrunk
		{
			get
			{
				return null;
			}
		}

		public PoliceCarTrunkDescription(string id, int index, Func<CarTrunkDescription> carTrunkFunc)
			: base(null, 0)
		{
		}
	}
}
