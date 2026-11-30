using System.Runtime.CompilerServices;
using Models.Utils.EnumItem;
using References.Attributes;

namespace Models.References.Helicopter
{
	[BinarySerializable]
	public class HelicopterChassisDescription : MyEnumItem
	{
		[CompilerGenerated]
		private readonly float _003CFrictionAcceleration_003Ek__BackingField;

		public float FrictionAcceleration
		{
			[CompilerGenerated]
			get
			{
				return _003CFrictionAcceleration_003Ek__BackingField;
			}
		}

		public HelicopterChassisDescription(string id, int index, float frictionAcceleration)
			: base(null, 0)
		{
		}
	}
}
