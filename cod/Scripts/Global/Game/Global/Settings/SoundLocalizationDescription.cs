using Framework.Replication.Enum;
using Framework.Replication.EnumItem;
using UnityEngine.Localization;

namespace Game.Global.Settings
{
	public class SoundLocalizationDescription : EnumItem
	{
		private const string _russianLanguageCode = "ru";

		private static readonly Enum<SoundLocalizationDescription> _enum;

		public static readonly SoundLocalizationDescription English;

		public static readonly SoundLocalizationDescription Russian;

		public static ReadOnlyEnum<SoundLocalizationDescription> Enum
		{
			get
			{
				return null;
			}
		}

		private SoundLocalizationDescription(string id)
			: base(null, 0)
		{
		}

		public static SoundLocalizationDescription FromLocaleOrDefault(Locale locale)
		{
			return null;
		}

		private static bool IsRussian(Locale locale)
		{
			return false;
		}
	}
}
