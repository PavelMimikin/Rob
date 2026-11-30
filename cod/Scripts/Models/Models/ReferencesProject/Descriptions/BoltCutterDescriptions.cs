using System.Runtime.CompilerServices;
using Framework.Replication.Enum;
using Models.References;

namespace Models.ReferencesProject.Descriptions
{
	public static class BoltCutterDescriptions
	{
		private static readonly Enum<BoltCutterDescription> _enum;

		[CompilerGenerated]
		private static readonly BoltCutterDescription _003CConsumable_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly BoltCutterDescription _003CNotConsumable_003Ek__BackingField;

		public static ReadOnlyEnum<BoltCutterDescription> Enum
		{
			get
			{
				return null;
			}
		}

		public static BoltCutterDescription Consumable
		{
			[CompilerGenerated]
			get
			{
				return _003CConsumable_003Ek__BackingField;
			}
		}

		public static BoltCutterDescription NotConsumable
		{
			[CompilerGenerated]
			get
			{
				return _003CNotConsumable_003Ek__BackingField;
			}
		}

		private static BoltCutterDescription New(string id, bool isConsumable)
		{
			return null;
		}
	}
}
