using System.Collections.Generic;
using Models.Data;

namespace Models.Models.Damage
{
	public class DamageModel
	{
		private readonly DamageData _data;

		public long DamageTickIndex
		{
			get
			{
				return 0L;
			}
		}

		public Dictionary<int, HitData>.KeyCollection Keys
		{
			get
			{
				return null;
			}
		}

		public DamageModel(DamageData data)
		{
		}

		public void Get(int characterId, out int damage, out bool isHead, out bool isArmor, out bool isGrenade)
		{
			damage = default(int);
			isHead = default(bool);
			isArmor = default(bool);
			isGrenade = default(bool);
		}

		public void Set(long damageTickIndex)
		{
		}

		public void SetHit(int battleCharacterId, int damage, bool isHead, bool isArmor)
		{
		}

		public void SetGrenadeHit(int battleCharacterId, bool isArmor)
		{
		}

		private void SetHit(int battleCharacterId, int damage, bool isHead, bool isArmor, bool isGrenade)
		{
		}

		public void ClearBeforeTickIndex(long tickIndex)
		{
		}
	}
}
