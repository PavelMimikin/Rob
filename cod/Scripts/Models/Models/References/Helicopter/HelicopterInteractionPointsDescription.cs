using System.Numerics;
using System.Runtime.CompilerServices;
using Models.References.Interact;
using Models.Utils.EnumItem;
using References.Attributes;

namespace Models.References.Helicopter
{
	[BinarySerializable]
	public class HelicopterInteractionPointsDescription : MyEnumItem
	{
		[CompilerGenerated]
		private readonly Vector3 _003CLocalInteractPoint_003Ek__BackingField;

		[CompilerGenerated]
		private readonly InteractDescription _003CInteractDescription_003Ek__BackingField;

		[CompilerGenerated]
		private readonly Vector3 _003CTrunkLocalInteractPoint_003Ek__BackingField;

		[CompilerGenerated]
		private readonly InteractDescription _003CTrunkInteractDescription_003Ek__BackingField;

		public Vector3 LocalInteractPoint
		{
			[CompilerGenerated]
			get
			{
				return _003CLocalInteractPoint_003Ek__BackingField;
			}
		}

		public InteractDescription InteractDescription
		{
			[CompilerGenerated]
			get
			{
				return _003CInteractDescription_003Ek__BackingField;
			}
		}

		public Vector3 TrunkLocalInteractPoint
		{
			[CompilerGenerated]
			get
			{
				return _003CTrunkLocalInteractPoint_003Ek__BackingField;
			}
		}

		public InteractDescription TrunkInteractDescription
		{
			[CompilerGenerated]
			get
			{
				return _003CTrunkInteractDescription_003Ek__BackingField;
			}
		}

		public HelicopterInteractionPointsDescription(string id, int index, Vector3 localInteractPoint, InteractDescription interactDescription, Vector3 trunkLocalInteractPoint, InteractDescription trunkInteractDescription)
			: base(null, 0)
		{
		}
	}
}
