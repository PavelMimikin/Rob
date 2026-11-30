using System.Runtime.CompilerServices;
using UnityEngine.InputSystem.LowLevel;

namespace UnityEngine.InputSystem.EnhancedTouch
{
	public class Finger
	{
		[CompilerGenerated]
		private readonly Touchscreen _003Cscreen_003Ek__BackingField;

		[CompilerGenerated]
		private readonly int _003Cindex_003Ek__BackingField;

		internal readonly InputStateHistory<TouchState> m_StateHistory;

		public Touchscreen screen
		{
			[CompilerGenerated]
			get
			{
				return _003Cscreen_003Ek__BackingField;
			}
		}

		public int index
		{
			[CompilerGenerated]
			get
			{
				return _003Cindex_003Ek__BackingField;
			}
		}

		public bool isActive
		{
			get
			{
				return false;
			}
		}

		public Vector2 screenPosition
		{
			get
			{
				//IL_0002: Unknown result type (might be due to invalid IL or missing references)
				//IL_0008: Unknown result type (might be due to invalid IL or missing references)
				return default(Vector2);
			}
		}

		public Touch lastTouch
		{
			get
			{
				return default(Touch);
			}
		}

		public Touch currentTouch
		{
			get
			{
				return default(Touch);
			}
		}

		public TouchHistory touchHistory
		{
			get
			{
				return default(TouchHistory);
			}
		}

		internal Finger(Touchscreen screen, int index, InputUpdateType updateMask)
		{
		}

		private static bool ShouldRecordTouch(InputControl control, double time, InputEventPtr eventPtr)
		{
			return false;
		}

		private void OnTouchRecorded(InputStateHistory.Record record)
		{
		}

		private Touch FindTouch(uint uniqueId)
		{
			return default(Touch);
		}

		internal TouchHistory GetTouchHistory(Touch touch)
		{
			return default(TouchHistory);
		}
	}
}
