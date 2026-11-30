using System.Numerics;
using System.Runtime.CompilerServices;
using Models.References.Interact;
using Models.Utils.EnumItem;
using References.Attributes;

namespace Models.References.CashLootNode
{
	[BinarySerializable]
	public class LocationCashLootNodeDescription : MyEnumItem
	{
		[CompilerGenerated]
		private readonly int _003CEntityId_003Ek__BackingField;

		[CompilerGenerated]
		private readonly Vector3 _003CPosition_003Ek__BackingField;

		[CompilerGenerated]
		private readonly Vector3 _003CInteractPoint_003Ek__BackingField;

		[CompilerGenerated]
		private readonly InteractDescription _003CInteractDescription_003Ek__BackingField;

		[CompilerGenerated]
		private readonly bool _003CIsLongRange_003Ek__BackingField;

		public int EntityId
		{
			[CompilerGenerated]
			get
			{
				return _003CEntityId_003Ek__BackingField;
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

		public bool IsLongRange
		{
			[CompilerGenerated]
			get
			{
				return _003CIsLongRange_003Ek__BackingField;
			}
		}

		public LocationCashLootNodeDescription(string id, int index, int entityId, Vector3 position, Vector3 interactPoint, InteractDescription interactDescription, bool isLongRange)
			: base(null, 0)
		{
		}
	}
}
