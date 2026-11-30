using System.Runtime.CompilerServices;
using Models.References.Interact;
using Models.Utils.EnumItem;
using References.Attributes;

namespace Models.References.BuilderLoot
{
	[BinarySerializable]
	public class BuilderLootDescription : MyEnumItem
	{
		[CompilerGenerated]
		private readonly int _003CMaxInventoryPagesCount_003Ek__BackingField;

		[CompilerGenerated]
		private readonly int _003CMaxCargoInventoryPagesCount_003Ek__BackingField;

		[CompilerGenerated]
		private readonly float _003CHeight_003Ek__BackingField;

		[CompilerGenerated]
		private readonly InteractDescription _003CInteractDescription_003Ek__BackingField;

		public int MaxInventoryPagesCount
		{
			[CompilerGenerated]
			get
			{
				return _003CMaxInventoryPagesCount_003Ek__BackingField;
			}
		}

		public int MaxCargoInventoryPagesCount
		{
			[CompilerGenerated]
			get
			{
				return _003CMaxCargoInventoryPagesCount_003Ek__BackingField;
			}
		}

		public float Height
		{
			[CompilerGenerated]
			get
			{
				return _003CHeight_003Ek__BackingField;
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

		public BuilderLootDescription(string id, int index, int maxInventoryPagesCount, int maxCargoInventoryPagesCount, float height, InteractDescription interactDescription)
			: base(null, 0)
		{
		}
	}
}
