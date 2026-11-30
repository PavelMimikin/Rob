using System;
using System.Runtime.CompilerServices;
using Models.Utils.EnumItem;
using References.Attributes;

namespace Models.References.MetalDetector
{
	[BinarySerializable]
	public class MetalDetectorDescription : MyEnumItem
	{
		[CompilerGenerated]
		private readonly Func<PhysicsMetalDetectorDescription> _003CPhysicsDescriptionFunc_003Ek__BackingField;

		public Func<PhysicsMetalDetectorDescription> PhysicsDescriptionFunc
		{
			[CompilerGenerated]
			get
			{
				return _003CPhysicsDescriptionFunc_003Ek__BackingField;
			}
		}

		public PhysicsMetalDetectorDescription PhysicsDescription
		{
			get
			{
				return null;
			}
		}

		public MetalDetectorDescription(string id, int index, Func<PhysicsMetalDetectorDescription> physicsDescriptionFunc)
			: base(null, 0)
		{
		}
	}
}
