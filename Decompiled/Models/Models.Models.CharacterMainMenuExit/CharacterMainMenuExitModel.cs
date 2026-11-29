using Framework.Replication.Data.Primitive;
using Models.References;

namespace Models.Models.CharacterMainMenuExit;

public class CharacterMainMenuExitModel
{
	private readonly IPrimitiveData<long> _ts;

	private readonly IPrimitiveData<MainMenuExitReasonDescription> _exitReasonDescription;

	public bool IsActive => false;

	public MainMenuExitReasonDescription Reason => null;

	public long Ts => 0L;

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
