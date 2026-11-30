using Framework.Replication.Data.Primitive;

namespace Models.Models.ClanBattleFlagCapture
{
	public class ClanBattleFlagCaptureModel
	{
		private readonly IPrimitiveData<int> _progress;

		private readonly IPrimitiveData<bool> _isPause;

		public bool IsPaused
		{
			get
			{
				return false;
			}
			set
			{
			}
		}

		public int Progress
		{
			get
			{
				return 0;
			}
			set
			{
			}
		}

		public bool IsFinished
		{
			get
			{
				return false;
			}
		}

		public ClanBattleFlagCaptureModel(IPrimitiveData<int> progress, IPrimitiveData<bool> isPause)
		{
		}
	}
}
