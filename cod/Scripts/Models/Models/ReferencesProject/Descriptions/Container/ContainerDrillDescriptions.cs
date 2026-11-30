using System.Runtime.CompilerServices;
using Framework.Replication.Enum;
using Models.References.Container;

namespace Models.ReferencesProject.Descriptions.Container
{
	public static class ContainerDrillDescriptions
	{
		private static readonly Enum<ContainerDrillDescription> _enum;

		[CompilerGenerated]
		private static readonly ContainerDrillDescription _003CNone_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly ContainerDrillDescription _003CEasy_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly ContainerDrillDescription _003CMedium_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly ContainerDrillDescription _003CHard_003Ek__BackingField;

		public static ReadOnlyEnum<ContainerDrillDescription> Enum
		{
			get
			{
				return null;
			}
		}

		public static ContainerDrillDescription None
		{
			[CompilerGenerated]
			get
			{
				return _003CNone_003Ek__BackingField;
			}
		}

		public static ContainerDrillDescription Easy
		{
			[CompilerGenerated]
			get
			{
				return _003CEasy_003Ek__BackingField;
			}
		}

		public static ContainerDrillDescription Medium
		{
			[CompilerGenerated]
			get
			{
				return _003CMedium_003Ek__BackingField;
			}
		}

		public static ContainerDrillDescription Hard
		{
			[CompilerGenerated]
			get
			{
				return _003CHard_003Ek__BackingField;
			}
		}

		private static ContainerDrillDescription New(string id, bool canBeDrilled, long drillTime)
		{
			return null;
		}
	}
}
