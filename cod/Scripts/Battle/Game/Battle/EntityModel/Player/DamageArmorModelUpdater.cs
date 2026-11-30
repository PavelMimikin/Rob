using System.Collections.Generic;
using ClientCore.Time;
using Core.Updater;
using Framework.Core.Now;
using Models.Models.Damage;

namespace Game.Battle.EntityModel.Player
{
	public class DamageArmorModelUpdater : IUpdater
	{
		private readonly DamageModel _damageModel;

		private readonly DamageArmorModel _damageArmorModel;

		private readonly TimeModel _time;

		private readonly int _armorTickTime;

		private readonly INow _now;

		private readonly List<int> _removeList;

		public DamageArmorModelUpdater(DamageModel damageModel, DamageArmorModel damageArmorModel, TimeModel time, float armorVisibleTime)
		{
		}

		public void Update()
		{
		}
	}
}
