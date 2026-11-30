using System.Collections.Generic;
using Models.References.Damage;

namespace Models.Models.DamageImmune
{
	public class DamageImmuneModel
	{
		private readonly Dictionary<DamageTypeDescription, long> _immuneEndTs;

		public bool IsImmuneTo(DamageTypeDescription damageType, long now)
		{
			return false;
		}

		public void SetImmune(DamageTypeDescription damageType, long immuneEndTs)
		{
		}
	}
}
