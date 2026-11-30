using UnityEngine.Localization;
using UnityEngine.Localization.Tables;

namespace UI
{
	internal class LocalizedStringBox : ILocalizationArgument<LocalizedString>
	{
		private LocalizedString _value;

		private TableReference _table;

		private TableEntryReference _tableEntry;

		public bool SetValue(LocalizedString value)
		{
			return false;
		}

		public override string ToString()
		{
			return null;
		}
	}
}
