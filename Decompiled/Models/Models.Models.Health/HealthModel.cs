using Framework.Replication.Data.Primitive;
using Models.Models.PrimitiveModel;

namespace Models.Models.Health;

public class HealthModel
{
	private readonly IPrimitiveData<int> _health;

	private readonly IPrimitiveModel<bool> _isDead;

	private readonly int _maxAmount;

	private readonly int _criticalHealth;

	public bool IsDead
	{
		get
		{
			return false;
		}
		set
		{
		}
	}

	public bool IsFull => false;

	public bool IsCriticalHealth => false;

	public float Ratio => 0f;

	public int MaxAmount => 0;

	public int Amount => 0;

	public HealthModel(IPrimitiveData<int> health, IPrimitiveModel<bool> isDead, int maxAmount, int criticalHealth)
	{
	}

	public void SetHealth(int value)
	{
	}

	public void Damage(int damage)
	{
	}

	public void Heal(int amount)
	{
	}
}
