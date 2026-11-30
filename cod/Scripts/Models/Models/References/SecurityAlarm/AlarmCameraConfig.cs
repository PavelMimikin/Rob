using System.Runtime.CompilerServices;
using References.Attributes;

namespace Models.References.SecurityAlarm
{
	[BinarySerializable]
	public class AlarmCameraConfig
	{
		[CompilerGenerated]
		private readonly int _003CMaxProgress_003Ek__BackingField;

		[CompilerGenerated]
		private readonly int _003CTickProgressHeatAmount_003Ek__BackingField;

		[CompilerGenerated]
		private readonly int _003CTickProgressChillAmount_003Ek__BackingField;

		public int MaxProgress
		{
			[CompilerGenerated]
			get
			{
				return _003CMaxProgress_003Ek__BackingField;
			}
		}

		public int TickProgressHeatAmount
		{
			[CompilerGenerated]
			get
			{
				return _003CTickProgressHeatAmount_003Ek__BackingField;
			}
		}

		public int TickProgressChillAmount
		{
			[CompilerGenerated]
			get
			{
				return _003CTickProgressChillAmount_003Ek__BackingField;
			}
		}

		public AlarmCameraConfig(int maxProgress, int tickProgressHeatAmount, int tickProgressChillAmount)
		{
		}
	}
}
