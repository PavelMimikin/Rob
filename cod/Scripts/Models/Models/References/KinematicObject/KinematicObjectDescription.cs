using System.Runtime.CompilerServices;
using Models.References.Colliders;
using References.Attributes;

namespace Models.References.KinematicObject
{
	[BinarySerializable]
	public class KinematicObjectDescription
	{
		[CompilerGenerated]
		private readonly CollidersDescription _003CColliders_003Ek__BackingField;

		public CollidersDescription Colliders
		{
			[CompilerGenerated]
			get
			{
				return _003CColliders_003Ek__BackingField;
			}
		}

		public KinematicObjectDescription(CollidersDescription colliders)
		{
		}
	}
}
