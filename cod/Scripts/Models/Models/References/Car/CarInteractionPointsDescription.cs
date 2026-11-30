using System.Numerics;
using System.Runtime.CompilerServices;
using Models.References.Interact;
using Models.Utils.EnumItem;
using References.Attributes;

namespace Models.References.Car
{
	[BinarySerializable]
	public class CarInteractionPointsDescription : MyEnumItem
	{
		[CompilerGenerated]
		private readonly Vector3 _003CLocalInteractPoint_003Ek__BackingField;

		[CompilerGenerated]
		private readonly InteractDescription _003CInteractDescription_003Ek__BackingField;

		[CompilerGenerated]
		private readonly Vector3 _003CTrunkLocalInteractPoint_003Ek__BackingField;

		[CompilerGenerated]
		private readonly InteractDescription _003CTrunkInteractDescription_003Ek__BackingField;

		[CompilerGenerated]
		private readonly Vector3 _003CHoodLocalInteractPoint_003Ek__BackingField;

		[CompilerGenerated]
		private readonly InteractDescription _003CHoodInteractDescription_003Ek__BackingField;

		[CompilerGenerated]
		private readonly Vector3 _003CUndercarriageLocalInteractPoint_003Ek__BackingField;

		[CompilerGenerated]
		private readonly InteractDescription _003CUndercarriageInteractDescription_003Ek__BackingField;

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

		public Vector3 HoodLocalInteractPoint
		{
			[CompilerGenerated]
			get
			{
				return _003CHoodLocalInteractPoint_003Ek__BackingField;
			}
		}

		public InteractDescription HoodInteractDescription
		{
			[CompilerGenerated]
			get
			{
				return _003CHoodInteractDescription_003Ek__BackingField;
			}
		}

		public Vector3 UndercarriageLocalInteractPoint
		{
			[CompilerGenerated]
			get
			{
				return _003CUndercarriageLocalInteractPoint_003Ek__BackingField;
			}
		}

		public InteractDescription UndercarriageInteractDescription
		{
			[CompilerGenerated]
			get
			{
				return _003CUndercarriageInteractDescription_003Ek__BackingField;
			}
		}

		public CarInteractionPointsDescription(string id, int index, Vector3 localInteractPoint, InteractDescription interactDescription, Vector3 trunkLocalInteractPoint, InteractDescription trunkInteractDescription, Vector3 hoodLocalInteractPoint, InteractDescription hoodInteractDescription, Vector3 undercarriageLocalInteractPoint, InteractDescription undercarriageInteractDescription)
			: base(null, 0)
		{
		}
	}
}
