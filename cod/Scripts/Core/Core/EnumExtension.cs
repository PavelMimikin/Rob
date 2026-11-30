using Framework.Replication.Enum;
using Framework.Replication.EnumItem;

namespace Core
{
	public static class EnumExtension
	{
		public static TDescription Description<TDescription>(this IdentifiedProperty<TDescription> identifiedProperty, ReadOnlyEnum<TDescription> @enum) where TDescription : class, IEnumItem
		{
			return null;
		}
	}
}
