using Framework.Replication.Data.Primitive;
using Models.Models.AimState;
using Models.Models.Aiming;
using Models.Models.Fire;
using Models.Models.MeleeAttack;
using Models.Models.Sprint;
using Models.References;
using Models.References.Weapon;

namespace Models.Models.WeaponReload
{
	public class WeaponReloadModel
	{
		private readonly IPrimitiveData<WeaponReloadStateDescription> _state;

		private readonly IPrimitiveData<long> _endTs;

		public WeaponReloadStateDescription State
		{
			get
			{
				return null;
			}
		}

		public long EndTs
		{
			get
			{
				return 0L;
			}
		}

		public bool IsInProcess
		{
			get
			{
				return false;
			}
		}

		public WeaponReloadModel(IPrimitiveData<WeaponReloadStateDescription> state, IPrimitiveData<long> endTs)
		{
		}

		public void SetState(WeaponReloadStateDescription state, long endTs)
		{
		}

		public void Stop()
		{
		}

		public bool CheckReload(bool isAimed, AimStateDescription aimState, bool isSprintActive, bool isSprintInTransition, bool isFireInProcess, bool isMeleeAttackActive)
		{
			return false;
		}

		public bool CheckReload(AimingModel aimingModel, AimStateModel aimStateModel, SprintModel sprintModel, FireModel fireModel, MeleeAttackModel meleeAttackModel)
		{
			return false;
		}
	}
}
