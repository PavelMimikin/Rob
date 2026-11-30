using System.Runtime.CompilerServices;
using Framework.Replication.Enum;
using Models.References.Steam;

namespace Models.ReferencesProject.Descriptions.Steam
{
	public static class SteamLanguageDescriptions
	{
		private static readonly Enum<SteamLanguageDescription> _enum;

		[CompilerGenerated]
		private static readonly SteamLanguageDescription _003CEn_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly SteamLanguageDescription _003CRu_003Ek__BackingField;

		public static ReadOnlyEnum<SteamLanguageDescription> Enum
		{
			get
			{
				return null;
			}
		}

		public static SteamLanguageDescription En
		{
			[CompilerGenerated]
			get
			{
				return _003CEn_003Ek__BackingField;
			}
		}

		public static SteamLanguageDescription Ru
		{
			[CompilerGenerated]
			get
			{
				return _003CRu_003Ek__BackingField;
			}
		}

		private static SteamLanguageDescription New(string id)
		{
			return null;
		}
	}
}
