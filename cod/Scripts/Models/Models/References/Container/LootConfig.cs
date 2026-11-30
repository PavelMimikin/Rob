using System.Runtime.CompilerServices;
using Models.References.Interact;
using References.Attributes;

namespace Models.References.Container
{
	[BinarySerializable]
	public class LootConfig
	{
		[CompilerGenerated]
		private readonly InteractDescription _003CInteractDescription_003Ek__BackingField;

		[CompilerGenerated]
		private readonly long _003CCharacterLootRemoveDelay_003Ek__BackingField;

		[CompilerGenerated]
		private readonly int _003CMaxCount_003Ek__BackingField;

		[CompilerGenerated]
		private readonly float _003CHeight_003Ek__BackingField;

		[CompilerGenerated]
		private readonly float _003CGravity_003Ek__BackingField;

		[CompilerGenerated]
		private readonly float _003CAirResistance_003Ek__BackingField;

		public InteractDescription InteractDescription
		{
			[CompilerGenerated]
			get
			{
				return _003CInteractDescription_003Ek__BackingField;
			}
		}

		public long CharacterLootRemoveDelay
		{
			[CompilerGenerated]
			get
			{
				return _003CCharacterLootRemoveDelay_003Ek__BackingField;
			}
		}

		public int MaxCount
		{
			[CompilerGenerated]
			get
			{
				return _003CMaxCount_003Ek__BackingField;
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

		public float Gravity
		{
			[CompilerGenerated]
			get
			{
				return _003CGravity_003Ek__BackingField;
			}
		}

		public float AirResistance
		{
			[CompilerGenerated]
			get
			{
				return _003CAirResistance_003Ek__BackingField;
			}
		}

		public LootConfig(InteractDescription interactDescription, long characterLootRemoveDelay, int maxCount, float height, float gravity, float airResistance)
		{
		}
	}
}
