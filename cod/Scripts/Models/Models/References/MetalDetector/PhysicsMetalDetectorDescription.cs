using System.Collections.Generic;
using System.Numerics;
using System.Runtime.CompilerServices;
using Models.Utils.EnumItem;
using References.Attributes;

namespace Models.References.MetalDetector
{
	[BinarySerializable]
	public class PhysicsMetalDetectorDescription : MyEnumItem
	{
		[CompilerGenerated]
		private readonly Vector3 _003CDetectAreaSize_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IReadOnlyList<PhysicBoxDescription> _003CColliders_003Ek__BackingField;

		public Vector3 DetectAreaSize
		{
			[CompilerGenerated]
			get
			{
				return _003CDetectAreaSize_003Ek__BackingField;
			}
		}

		public IReadOnlyList<PhysicBoxDescription> Colliders
		{
			[CompilerGenerated]
			get
			{
				return _003CColliders_003Ek__BackingField;
			}
		}

		public PhysicsMetalDetectorDescription(string id, int index, Vector3 detectAreaSize, IReadOnlyList<PhysicBoxDescription> colliders)
			: base(null, 0)
		{
		}
	}
}
