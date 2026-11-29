using Framework.Replication.Data.Primitive;
using Models.Data;
using Models.References.Character;

namespace Models.Models.BattleCharacterStamina;

public class BattleCharacterStaminaModel
{
	private readonly TimestampData _directionChangeTs;

	private readonly IPrimitiveData<int> _directionChangeAmount;

	private readonly IPrimitiveData<bool> _decreaseDirection;

	public BattleCharacterStaminaConfig Config { get; }

	public long DirectionChangeTs
	{
		get
		{
			return 0L;
		}
		set
		{
		}
	}

	public int DirectionChangeAmount
	{
		get
		{
			return 0;
		}
		set
		{
		}
	}

	public bool DecreaseDirection
	{
		get
		{
			return false;
		}
		set
		{
		}
	}

	public BattleCharacterStaminaModel(BattleCharacterStaminaConfig config, TimestampData directionChangeTs, IPrimitiveData<int> directionChangeAmount, IPrimitiveData<bool> decreaseDirection)
	{
	}
}
