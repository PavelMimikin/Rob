using Framework.Replication.Data.Primitive;
using Models.Models.PrimitiveModel;

namespace Models.Models.Health
{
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

		public bool IsFull
		{
			get
			{
				return false;
			}
		}

		public bool IsCriticalHealth
		{
			get
			{
				return false;
			}
		}

		public float Ratio
		{
			get
			{
				return 0f;
			}
		}

		public int MaxAmount
		{
			get
			{
				return 0;
			}
		}

		public int Amount
		{
			get
			{
				return 0;
			}
		}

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
}
