using Framework.Replication.Data.Primitive;
using Models.References;

namespace Models.Models.CharacterMainMenuExit
{
	public class CharacterMainMenuExitModel
	{
		private readonly IPrimitiveData<long> _ts;

		private readonly IPrimitiveData<MainMenuExitReasonDescription> _exitReasonDescription;

		public bool IsActive
		{
			get
			{
				return false;
			}
		}

		public MainMenuExitReasonDescription Reason
		{
			get
			{
				return null;
			}
		}

		public long Ts
		{
			get
			{
				return 0L;
			}
		}

		public CharacterMainMenuExitModel(IPrimitiveData<long> ts, IPrimitiveData<MainMenuExitReasonDescription> exitReasonDescription)
		{
		}

		public void Set(long ts, MainMenuExitReasonDescription reason)
		{
		}

		public void Clear()
		{
		}
	}
}
