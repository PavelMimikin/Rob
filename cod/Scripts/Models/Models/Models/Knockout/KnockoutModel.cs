using System;
using System.Runtime.CompilerServices;
using Framework.Replication.Data.Primitive;
using Models.References;
using Models.References.Battle;
using Models.References.Character;
using Models.References.Grenade;
using Models.References.Knockout;
using Models.References.Weapon;
using Models.Utils.Collections.EventsSet;

namespace Models.Models.Knockout
{
	public class KnockoutModel
	{
		private readonly IPrimitiveData<long> _endTs;

		private readonly IPrimitiveData<KnockoutPhaseDescription> _knockoutPhase;

		private readonly IPrimitiveData<int> _knockoutHitDirectionSectorIndex;

		[CompilerGenerated]
		private readonly IEventsSet<int> _003CCops_003Ek__BackingField;

		private int _knockoutHitDirectionSectorIndexCache;

		private float _knockoutHitDirectionCharacterYawCache;

		private float _knockoutHitDirectionXCache;

		private float _knockoutHitDirectionZCache;

		public int KillerId { get; private set; }

		public long KillerPublicId { get; private set; }

		public string KillerNickname { get; private set; }

		public string KillerClanTag { get; private set; }

		public PlayerRoleDescription KillerRole { get; private set; }

		public WeaponDescription Weapon { get; private set; }

		public GrenadeDescription Grenade { get; private set; }

		public KnockoutReasonDescription Reason { get; private set; }

		public PlayerRoleDescription TargetRole { get; private set; }

		public bool IsSurrendered { get; private set; }

		public bool IsHandcuffing { get; private set; }

		public bool IsHandcuffed { get; private set; }

		public IEventsSet<int> Cops
		{
			[CompilerGenerated]
			get
			{
				return _003CCops_003Ek__BackingField;
			}
		}

		public bool HasKillerData
		{
			get
			{
				return false;
			}
		}

		public bool IsKnockedOut
		{
			get
			{
				return false;
			}
		}

		public bool IsDelayAfterRevive
		{
			get
			{
				return false;
			}
		}

		public long EndTs
		{
			get
			{
				return 0L;
			}
		}

		public int KnockoutHitDirectionSectorIndex
		{
			get
			{
				return 0;
			}
		}

		public KnockoutModel(IPrimitiveData<long> endTs, IPrimitiveData<KnockoutPhaseDescription> knockoutPhase, IPrimitiveData<int> knockoutHitDirectionSectorIndex)
		{
		}

		public ValueTuple<float, float> CalculateKnockoutHitDirectionForCharacterRotation(float characterYaw)
		{
			return default(ValueTuple<float, float>);
		}

		public bool IsMobile(long now)
		{
			return false;
		}

		public void SetKillerData(int id, long publicId, string nickname, string clanTag, PlayerRoleDescription role, WeaponDescription weapon, GrenadeDescription grenade)
		{
		}

		public void KnockOut(long now)
		{
		}

		public void Set(KnockoutReasonDescription reason, PlayerRoleDescription targetRole, CharacterKnockoutOrDeathRobberStateDescription targetRobberState, int knockoutHitDirectionSectorIndex)
		{
		}

		public void Revive(long now)
		{
		}

		public void IncreaseKnockoutDuration(long reviveDuration)
		{
		}

		public void Clear()
		{
		}
	}
}
