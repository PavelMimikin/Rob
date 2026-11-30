using System.Numerics;
using System.Runtime.CompilerServices;

namespace Game.Battle.EntityModel.Player
{
	[IsReadOnly]
	public struct ShotArgs
	{
		[CompilerGenerated]
		private readonly long _003CTs_003Ek__BackingField;

		[CompilerGenerated]
		private readonly Vector3 _003CPosition_003Ek__BackingField;

		[CompilerGenerated]
		private readonly Vector3 _003CLookDirection_003Ek__BackingField;

		public long Ts
		{
			[CompilerGenerated]
			get
			{
				return _003CTs_003Ek__BackingField;
			}
		}

		public Vector3 Position
		{
			[CompilerGenerated]
			get
			{
				return _003CPosition_003Ek__BackingField;
			}
		}

		public Vector3 LookDirection
		{
			[CompilerGenerated]
			get
			{
				return _003CLookDirection_003Ek__BackingField;
			}
		}

		public ShotArgs(long ts, Vector3 position, Vector3 lookDirection)
		{
			_003CTs_003Ek__BackingField = 0L;
			_003CPosition_003Ek__BackingField = default(Vector3);
			_003CLookDirection_003Ek__BackingField = default(Vector3);
		}
	}
}
