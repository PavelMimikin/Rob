using System.Runtime.CompilerServices;
using Framework.Replication.Enum;
using Framework.Replication.EnumItem;

namespace Models.References
{
	public class PingMarkTypeDescription : EnumItem
	{
		private static readonly Enum<PingMarkTypeDescription> _enum;

		public static float MaxDistance;

		public static float MaxDistanceSqr;

		[CompilerGenerated]
		private static readonly PingMarkTypeDescription _003CPoint_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly PingMarkTypeDescription _003CLoot_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly PingMarkTypeDescription _003CCar_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly PingMarkTypeDescription _003CCharacterFriend_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly PingMarkTypeDescription _003CCharacterEnemy_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly PingMarkTypeDescription _003CObserverEnemy_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly PingMarkTypeDescription _003CHelicopter_003Ek__BackingField;

		public static ReadOnlyEnum<PingMarkTypeDescription> Enum
		{
			get
			{
				return null;
			}
		}

		public static PingMarkTypeDescription Point
		{
			[CompilerGenerated]
			get
			{
				return _003CPoint_003Ek__BackingField;
			}
		}

		public static PingMarkTypeDescription Loot
		{
			[CompilerGenerated]
			get
			{
				return _003CLoot_003Ek__BackingField;
			}
		}

		public static PingMarkTypeDescription Car
		{
			[CompilerGenerated]
			get
			{
				return _003CCar_003Ek__BackingField;
			}
		}

		public static PingMarkTypeDescription CharacterFriend
		{
			[CompilerGenerated]
			get
			{
				return _003CCharacterFriend_003Ek__BackingField;
			}
		}

		public static PingMarkTypeDescription CharacterEnemy
		{
			[CompilerGenerated]
			get
			{
				return _003CCharacterEnemy_003Ek__BackingField;
			}
		}

		public static PingMarkTypeDescription ObserverEnemy
		{
			[CompilerGenerated]
			get
			{
				return _003CObserverEnemy_003Ek__BackingField;
			}
		}

		public static PingMarkTypeDescription Helicopter
		{
			[CompilerGenerated]
			get
			{
				return _003CHelicopter_003Ek__BackingField;
			}
		}

		private PingMarkTypeDescription(string id)
			: base(null, 0)
		{
		}
	}
}
