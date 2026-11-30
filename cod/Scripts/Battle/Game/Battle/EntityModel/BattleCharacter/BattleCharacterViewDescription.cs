using System.Collections.Generic;
using AK.Wwise;
using Game.Global.CharacterAnimation.ViewDescriptions;
using Kefir.InspectorAttributes;
using UnityEngine;

namespace Game.Battle.EntityModel.BattleCharacter
{
	public class BattleCharacterViewDescription : ScriptableObject, ISerializationCallbackReceiver
	{
		private const int _toServerTime = 1000;

		[SerializeField]
		[Range(0.1f, 1000f)]
		private float _firstFootstepCooldown;

		[field: SerializeField]
		public Event StartFire { get; private set; }

		[field: SerializeField]
		public Event StopFire { get; private set; }

		[field: SerializeField]
		public Event StopImmediately { get; private set; }

		[field: SerializeField]
		public Event ReloadCast { get; private set; }

		[field: SerializeField]
		public Event ReloadPostCast { get; private set; }

		[field: SerializeField]
		public Event Unlock { get; private set; }

		[field: SerializeField]
		public Event RepairBreach { get; private set; }

		[field: SerializeField]
		public Event Hide { get; private set; }

		[field: SerializeField]
		public Event UseItem { get; private set; }

		[field: SerializeField]
		public Event Dead { get; private set; }

		[field: SerializeField]
		public Event Kill { get; private set; }

		[field: SerializeField]
		public Event BlankWeapon { get; private set; }

		[field: SerializeField]
		public Event AttentionUp { get; private set; }

		[field: SerializeField]
		public Event TakeLoot { get; private set; }

		[field: SerializeField]
		public Event TakingArrestBag { get; private set; }

		[field: SerializeField]
		public Event ArrestBag { get; private set; }

		[field: SerializeField]
		public Event CopScream { get; private set; }

		[field: SerializeField]
		public Event Bollard { get; private set; }

		[field: SerializeField]
		public Event BollardUnavailable { get; private set; }

		[field: SerializeField]
		public Event HandcuffsArrest { get; private set; }

		[field: SerializeField]
		public Event FindRareLoot { get; private set; }

		[field: SerializeField]
		public Event HandcuffsBreak { get; private set; }

		[field: SerializeField]
		public Event HandsUp { get; private set; }

		[field: SerializeField]
		public Event BecomeRobber { get; private set; }

		[field: TooltipIcon("Переодевание в грабителя (музыка)", null)]
		[field: SerializeField]
		public Event CinematicRobberMusic { get; private set; }

		[field: SerializeField]
		public Event RobberReady { get; private set; }

		[field: SerializeField]
		public Event ThreatenSound { get; private set; }

		[field: SerializeField]
		public Event LootingNodeSound { get; private set; }

		[field: SerializeField]
		public Event FinishLootingNodeSound { get; private set; }

		[field: SerializeField]
		public Event SearchingTrashSound { get; private set; }

		[field: SerializeField]
		public Event FinishSearchingTrashSound { get; private set; }

		[field: SerializeField]
		public Event DestroyArmor { get; private set; }

		[field: SerializeField]
		public Event TakeItemInHands { get; private set; }

		[field: SerializeField]
		public Event TakeAwayItemFromHands { get; private set; }

		[field: SerializeField]
		public Event AimEnter { get; private set; }

		[field: SerializeField]
		public Event AimExit { get; private set; }

		[field: SerializeField]
		public Event BulletWhistle { get; private set; }

		[field: SerializeField]
		public Event Jump { get; private set; }

		[field: SerializeField]
		public List<DistanceEvent> Grounded { get; private set; }

		[field: SerializeField]
		public Event Crouch { get; private set; }

		[field: SerializeField]
		public Event ReceiveDamageFromEnvironment { get; private set; }

		[field: SerializeField]
		public Event ReceiveDamageDropArmor { get; private set; }

		[field: SerializeField]
		public Event KnockoutSound { get; private set; }

		[field: SerializeField]
		public Event KnockdownGrounded { get; private set; }

		[field: SerializeField]
		public Event ReviveSound { get; private set; }

		[field: SerializeField]
		public Event DistantUseKinematic { get; private set; }

		[field: SerializeField]
		public Event RaidDefenseBlock { get; private set; }

		[field: SerializeField]
		public Event RepairDefenseBlock { get; private set; }

		[field: SerializeField]
		public Event FirstAidCabinetUseSound { get; private set; }

		[field: SerializeField]
		public Event FirstAidCabinetFinishUseSound { get; private set; }

		[field: SerializeField]
		public Event ChargedWorkbenchCabinetUseSound { get; private set; }

		[field: SerializeField]
		public Event ChargedWorkbenchCabinetFinishUseSound { get; private set; }

		[field: SerializeField]
		public Event MeleeAttack { get; private set; }

		[field: SerializeField]
		public Event HitMarkerArmour { get; private set; }

		[field: SerializeField]
		public Event HitMarkerArmourCritical { get; private set; }

		[field: SerializeField]
		public Event HitMarkerFlesh { get; private set; }

		[field: SerializeField]
		public Event HitMarkerFleshCritical { get; private set; }

		[field: SerializeField]
		public Switch FootstepWalk { get; private set; }

		[field: SerializeField]
		public Switch FootstepCrouch { get; private set; }

		[field: SerializeField]
		public Switch FootstepSprint { get; private set; }

		[field: SerializeField]
		public Switch FootstepKnocked { get; private set; }

		[field: SerializeField]
		public Event FootstepWhenTurning { get; private set; }

		[field: SerializeField]
		public Event LowStamina { get; private set; }

		[field: SerializeField]
		public Event ZeroStamina { get; private set; }

		[field: SerializeField]
		public Switch BelongingSelf { get; private set; }

		[field: SerializeField]
		public Switch BelongingOther { get; private set; }

		[field: SerializeField]
		public Event BodyCarCollision { get; private set; }

		[field: SerializeField]
		public Event WaterDeath { get; private set; }

		[field: SerializeField]
		public Switch Indoor { get; private set; }

		[field: SerializeField]
		public Switch Outdoor { get; private set; }

		[field: SerializeField]
		public RTPC Velocity { get; private set; }

		[field: SerializeField]
		public Event BecomeCop { get; private set; }

		[field: Header("Battle mode")]
		[field: SerializeField]
		public Event ExtendBattleMode { get; private set; }

		[field: SerializeField]
		public Event StopBattleMode { get; private set; }

		[field: SerializeField]
		public Event BattleMode { get; private set; }

		public long FirstFootstepCooldown { get; private set; }

		[field: SerializeField]
		[field: Range(0.01f, 15f)]
		public float JogToKnockoutSpeedRatio { get; private set; }

		[field: SerializeField]
		public RTPC PlayerHp { get; private set; }

		[field: SerializeField]
		public float FarLODDistance { get; private set; }

		[field: SerializeField]
		public float MidLODDistance { get; private set; }

		[field: SerializeField]
		public float CloseLODDistance { get; private set; }

		[field: SerializeField]
		public Switch SoundSource3d { get; private set; }

		[field: SerializeField]
		public Switch SoundSourceUI { get; private set; }

		[field: SerializeField]
		public CharacterAnimatorControllerViewDescriptions AnimatorControllers { get; private set; }

		public void OnBeforeSerialize()
		{
		}

		public void OnAfterDeserialize()
		{
		}
	}
}
