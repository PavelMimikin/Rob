using System.Runtime.CompilerServices;
using Framework.Replication.Enum;
using Framework.Replication.EnumItem;

namespace Game.Global.Settings
{
	public class GrassVisibleDistanceDescription : EnumItem
	{
		private static readonly Enum<GrassVisibleDistanceDescription> _enum;

		[CompilerGenerated]
		private readonly float _003CDistance_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly GrassVisibleDistanceDescription _003CLow_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly GrassVisibleDistanceDescription _003CMedium_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly GrassVisibleDistanceDescription _003CHigh_003Ek__BackingField;

		public static ReadOnlyEnum<GrassVisibleDistanceDescription> Enum
		{
			get
			{
				return null;
			}
		}

		public float Distance
		{
			[CompilerGenerated]
			get
			{
				return _003CDistance_003Ek__BackingField;
			}
		}

		public static GrassVisibleDistanceDescription Low
		{
			[CompilerGenerated]
			get
			{
				return _003CLow_003Ek__BackingField;
			}
		}

		public static GrassVisibleDistanceDescription Medium
		{
			[CompilerGenerated]
			get
			{
				return _003CMedium_003Ek__BackingField;
			}
		}

		public static GrassVisibleDistanceDescription High
		{
			[CompilerGenerated]
			get
			{
				return _003CHigh_003Ek__BackingField;
			}
		}

		private GrassVisibleDistanceDescription(string id, float distance)
			: base(null, 0)
		{
		}
	}
}
