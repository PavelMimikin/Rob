using System.Numerics;
using System.Runtime.CompilerServices;
using Models.References.Builder;
using Models.References.Interact;

namespace Models.References.MoneyWorkbench
{
	public class LocationMoneyWorkbenchDescription
	{
		[CompilerGenerated]
		private readonly MoneyWorkbenchDescription _003CDescription_003Ek__BackingField;

		[CompilerGenerated]
		private readonly MoneyWorkbenchEntityIds _003CEntityIds_003Ek__BackingField;

		[CompilerGenerated]
		private readonly Vector3 _003CPosition_003Ek__BackingField;

		[CompilerGenerated]
		private readonly Quaternion _003COrientation_003Ek__BackingField;

		[CompilerGenerated]
		private readonly Vector3 _003CInteractPoint_003Ek__BackingField;

		[CompilerGenerated]
		private readonly InteractDescription _003CInteractDescription_003Ek__BackingField;

		public MoneyWorkbenchDescription Description
		{
			[CompilerGenerated]
			get
			{
				return _003CDescription_003Ek__BackingField;
			}
		}

		public MoneyWorkbenchEntityIds EntityIds
		{
			[CompilerGenerated]
			get
			{
				return _003CEntityIds_003Ek__BackingField;
			}
		}

		public Vector3 Position
		{
			[CompilerGenerated]
			get
			{
				return _003CPosition_003Ek__BackingField;
			}
		}

		public Quaternion Orientation
		{
			[CompilerGenerated]
			get
			{
				return _003COrientation_003Ek__BackingField;
			}
		}

		public Vector3 InteractPoint
		{
			[CompilerGenerated]
			get
			{
				return _003CInteractPoint_003Ek__BackingField;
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

		public LocationMoneyWorkbenchDescription(MoneyWorkbenchDescription description, MoneyWorkbenchEntityIds entityIds, Vector3 position, Quaternion orientation, Vector3 interactPoint, InteractDescription interactDescription)
		{
		}
	}
}
