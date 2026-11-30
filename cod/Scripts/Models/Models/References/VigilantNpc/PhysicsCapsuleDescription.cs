using System.Runtime.CompilerServices;
using Models.Utils.EnumItem;
using References.Attributes;

namespace Models.References.VigilantNpc
{
	[BinarySerializable]
	public class PhysicsCapsuleDescription : MyEnumItem
	{
		[CompilerGenerated]
		private readonly float _003CLength_003Ek__BackingField;

		[CompilerGenerated]
		private readonly float _003CRadius_003Ek__BackingField;

		public float Length
		{
			[CompilerGenerated]
			get
			{
				return _003CLength_003Ek__BackingField;
			}
		}

		public float Radius
		{
			[CompilerGenerated]
			get
			{
				return _003CRadius_003Ek__BackingField;
			}
		}

		public PhysicsCapsuleDescription(string id, int index, float length, float radius)
			: base(null, 0)
		{
		}
	}
}
