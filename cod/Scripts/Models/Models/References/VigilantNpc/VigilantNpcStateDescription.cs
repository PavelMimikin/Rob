using System.Runtime.CompilerServices;
using Framework.Replication.Enum;
using Framework.Replication.EnumItem;

namespace Models.References.VigilantNpc
{
	public class VigilantNpcStateDescription : EnumItem
	{
		private static readonly Enum<VigilantNpcStateDescription> _enum;

		[CompilerGenerated]
		private readonly bool _003CIsInteractAvailable_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly VigilantNpcStateDescription _003CIdle_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly VigilantNpcStateDescription _003CDetect_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly VigilantNpcStateDescription _003CAlarmToCall_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly VigilantNpcStateDescription _003CAlarmToDetect_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly VigilantNpcStateDescription _003CCall_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly VigilantNpcStateDescription _003CHandsUp_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly VigilantNpcStateDescription _003CDead_003Ek__BackingField;

		public static ReadOnlyEnum<VigilantNpcStateDescription> Enum
		{
			get
			{
				return null;
			}
		}

		public bool IsInteractAvailable
		{
			[CompilerGenerated]
			get
			{
				return _003CIsInteractAvailable_003Ek__BackingField;
			}
		}

		public static VigilantNpcStateDescription Idle
		{
			[CompilerGenerated]
			get
			{
				return _003CIdle_003Ek__BackingField;
			}
		}

		public static VigilantNpcStateDescription Detect
		{
			[CompilerGenerated]
			get
			{
				return _003CDetect_003Ek__BackingField;
			}
		}

		public static VigilantNpcStateDescription AlarmToCall
		{
			[CompilerGenerated]
			get
			{
				return _003CAlarmToCall_003Ek__BackingField;
			}
		}

		public static VigilantNpcStateDescription AlarmToDetect
		{
			[CompilerGenerated]
			get
			{
				return _003CAlarmToDetect_003Ek__BackingField;
			}
		}

		public static VigilantNpcStateDescription Call
		{
			[CompilerGenerated]
			get
			{
				return _003CCall_003Ek__BackingField;
			}
		}

		public static VigilantNpcStateDescription HandsUp
		{
			[CompilerGenerated]
			get
			{
				return _003CHandsUp_003Ek__BackingField;
			}
		}

		public static VigilantNpcStateDescription Dead
		{
			[CompilerGenerated]
			get
			{
				return _003CDead_003Ek__BackingField;
			}
		}

		private VigilantNpcStateDescription(string id, bool isInteractAvailable)
			: base(null, 0)
		{
		}
	}
}
