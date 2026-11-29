using Framework.Replication.Data.Primitive;
using Models.References;
using Models.References.Battle;
using Models.References.Character;

namespace Models.Models.CharacterDeath;

public class CharacterDeathModel
{
	private readonly IPrimitiveData<long> _ts;

	private readonly IPrimitiveData<string> _killerName;

	private readonly IPrimitiveData<long> _killerPublicId;

	private readonly IPrimitiveData<DeathReasonDescription> _reason;

	private readonly IPrimitiveData<string> _killerClanTag;

	public long Ts => 0L;

	public string KillerName => null;

	public string KillerClanTag => null;

	public PlayerRoleDescription KillerRole { get; private set; }

	public long KillerPublicId => 0L;

	public DeathReasonDescription Reason => null;

	public bool IsSurrendered { get; private set; }

	public bool IsHandcuffing { get; private set; }

	public bool IsHandcuffed { get; private set; }

	public CharacterDeathModel(IPrimitiveData<long> ts, IPrimitiveData<string> killerName, IPrimitiveData<long> killerPublicId, IPrimitiveData<DeathReasonDescription> reason, IPrimitiveData<string> killerClanTag)
	{
	}

	public void SetDead(long ts, string killerName, string killerClanTag, PlayerRoleDescription killerRole, long killerPublicId, DeathReasonDescription reason, CharacterKnockoutOrDeathRobberStateDescription robberState)
	{
	}

	public void Clear()
	{
	}
}
