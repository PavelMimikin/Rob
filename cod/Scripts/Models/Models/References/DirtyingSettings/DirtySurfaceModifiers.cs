using System.Runtime.CompilerServices;
using References.Attributes;

namespace Models.References.DirtyingSettings
{
	[BinarySerializable]
	public class DirtySurfaceModifiers
	{
		[CompilerGenerated]
		private readonly float _003CDirtySpeed_003Ek__BackingField;

		[CompilerGenerated]
		private readonly float _003CClearSpeed_003Ek__BackingField;

		[CompilerGenerated]
		private readonly float _003CMinDirtyRange_003Ek__BackingField;

		[CompilerGenerated]
		private readonly float _003CMaxDirtyRange_003Ek__BackingField;

		[CompilerGenerated]
		private readonly float _003CSpeedToDirty_003Ek__BackingField;

		[CompilerGenerated]
		private readonly float _003CSpeedToDirtySqr_003Ek__BackingField;

		public float DirtySpeed
		{
			[CompilerGenerated]
			get
			{
				return _003CDirtySpeed_003Ek__BackingField;
			}
		}

		public float ClearSpeed
		{
			[CompilerGenerated]
			get
			{
				return _003CClearSpeed_003Ek__BackingField;
			}
		}

		public float MinDirtyRange
		{
			[CompilerGenerated]
			get
			{
				return _003CMinDirtyRange_003Ek__BackingField;
			}
		}

		public float MaxDirtyRange
		{
			[CompilerGenerated]
			get
			{
				return _003CMaxDirtyRange_003Ek__BackingField;
			}
		}

		public float SpeedToDirty
		{
			[CompilerGenerated]
			get
			{
				return _003CSpeedToDirty_003Ek__BackingField;
			}
		}

		public float SpeedToDirtySqr
		{
			[CompilerGenerated]
			get
			{
				return _003CSpeedToDirtySqr_003Ek__BackingField;
			}
		}

		public DirtySurfaceModifiers(float dirtySpeed, float clearSpeed, float minDirtyRange, float maxDirtyRange, float speedToDirty)
		{
		}
	}
}
