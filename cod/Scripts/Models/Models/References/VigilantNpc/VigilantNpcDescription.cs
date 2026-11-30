using System;
using System.Runtime.CompilerServices;
using Models.Utils.EnumItem;
using References.Attributes;

namespace Models.References.VigilantNpc
{
	[BinarySerializable]
	public class VigilantNpcDescription : MyEnumItem
	{
		[CompilerGenerated]
		private readonly Func<PhysicsCapsuleDescription> _003CPhysicsCapsuleFunc_003Ek__BackingField;

		public Func<PhysicsCapsuleDescription> PhysicsCapsuleFunc
		{
			[CompilerGenerated]
			get
			{
				return _003CPhysicsCapsuleFunc_003Ek__BackingField;
			}
		}

		public PhysicsCapsuleDescription PhysicsCapsule
		{
			get
			{
				return null;
			}
		}

		public VigilantNpcDescription(string id, int index, Func<PhysicsCapsuleDescription> physicsCapsuleFunc)
			: base(null, 0)
		{
		}
	}
}
