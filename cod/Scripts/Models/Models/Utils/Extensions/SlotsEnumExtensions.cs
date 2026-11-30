using System;
using Framework.Replication.Enum;
using Framework.Replication.EnumItem;

namespace Models.Utils.Extensions
{
	public static class SlotsEnumExtensions
	{
		public static ReadOnlyEnum<TSlot> BuildSlotsEnum<TSlotsSource, TSlot>(ReadOnlyEnum<TSlotsSource> slotsSourceDescriptions, Func<TSlotsSource, int> getSlotsCount, Func<string, int, TSlot> buildSlot) where TSlotsSource : class, IEnumItem where TSlot : class, IEnumItem
		{
			return null;
		}
	}
}
