using UnityEngine;

namespace Game.Battle.PhysicsDebug.View
{
	public class PhysicsDebugView : MonoBehaviour
	{
		[SerializeField]
		private int _maxTimelineLength;

		[Space]
		[SerializeField]
		public bool Enabled;

		[SerializeField]
		public bool DebugMode;

		[Space]
		[SerializeField]
		private int _recordIndex;

		[SerializeField]
		private int _recordSubIndex;

		[SerializeField]
		private int _recordsCount;

		[SerializeField]
		private bool _stepForward;

		[SerializeField]
		private bool _stepBackward;

		[Space]
		[SerializeField]
		private bool _debugSubSteps;

		[Space]
		[SerializeField]
		private bool _debugModeShowServer;

		[SerializeField]
		private bool _debugModeShowClient;

		[SerializeField]
		private bool _debugModeShowView;

		public int MaxTimelineLength
		{
			get
			{
				return 0;
			}
		}

		public int RecordIndex
		{
			get
			{
				return 0;
			}
			set
			{
			}
		}

		public int RecordSubIndex
		{
			get
			{
				return 0;
			}
			set
			{
			}
		}

		public int RecordsCount
		{
			get
			{
				return 0;
			}
			set
			{
			}
		}

		public bool StepForward
		{
			get
			{
				return false;
			}
			set
			{
			}
		}

		public bool StepBackward
		{
			get
			{
				return false;
			}
			set
			{
			}
		}

		public bool DebugSubSteps
		{
			get
			{
				return false;
			}
		}

		public bool DebugModeShowServer
		{
			get
			{
				return false;
			}
		}

		public bool DebugModeShowClient
		{
			get
			{
				return false;
			}
		}

		public bool DebugModeShowView
		{
			get
			{
				return false;
			}
		}
	}
}
