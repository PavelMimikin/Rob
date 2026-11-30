using Framework.Replication.Enum;
using Framework.Replication.EnumItem;

namespace Models.References
{
	public class MainMenuExitReasonDescription : EnumItem
	{
		private static readonly Enum<MainMenuExitReasonDescription> _enum;

		public static MainMenuExitReasonDescription ByUser;

		public static MainMenuExitReasonDescription ByAfk;

		public static ReadOnlyEnum<MainMenuExitReasonDescription> Enum
		{
			get
			{
				return null;
			}
		}

		private MainMenuExitReasonDescription(string id)
			: base(null, 0)
		{
		}
	}
}
