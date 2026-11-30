using System.Collections.Generic;
using Content.ContentWrappers;
using Game.Battle.Entities.BattleCharacter;
using Game.Battle.Entities.BattleCharacter.Views;
using Game.Battle.Entities.Shared;
using Game.Battle.EntityModel.BattleCharacter.HeadManualControl;
using Game.Battle.EntityModel.BattleCharacter.Rotation;
using Game.Global;
using Models.References.Cargo;
using UnityEngine;

namespace Game.Battle.EntityModel.BattleCharacter
{
	public class CharacterAnimationView : MonoBehaviour, IComponentContent, IVelocityAnimationView
	{
		private enum StopAnimationType
		{
			None = 0,
			Movement = 1,
			HandsUp = 2
		}

		public enum State
		{
			Grounded = 0,
			Falling = 1,
			FallingFromHeight = 2,
			Jumping = 3,
			Swimming = 4
		}

		public enum ArrestedEnterState
		{
			Default = 0,
			FromKnockout = 1
		}

		private struct Parameter
		{
			public float Float;

			public int Int;

			public bool Bool;
		}

		private struct LayerState
		{
			public int StateHash;

			public float NormalizedTime;

			public float Weight;
		}

		[SerializeField]
		private Animator _animator;

		[SerializeField]
		private float stopMoveThreshold;

		[SerializeField]
		private float _sprintTurnSpeedSmoothTime;

		[SerializeField]
		private float _grenadeSwingSmoothTime;

		[Header("Phase Matching")]
		[SerializeField]
		private float _stopCrossfadeDuration;

		[Header("State Thresholds")]
		[SerializeField]
		private float _startStopThreshold;

		[SerializeField]
		[Range(0f, 180f)]
		private float _sprintTurnAngle;

		[SerializeField]
		private float _startToIdleTransitionTime;

		[SerializeField]
		private float _startToStopTransitionTime;

		[SerializeField]
		private float _startToStopTransitionOffset;

		private readonly Dictionary<int, Parameter> _copyOfParameters;

		private readonly List<LayerState> _copyOfLayerStates;

		private float _crossFadingToStopEndTs;

		[field: SerializeField]
		public CharacterHeadManualControlView HeadManualControlView { get; private set; }

		[field: SerializeField]
		public CharacterTorsoDeformationView CharacterTorsoDeformationView { get; private set; }

		[field: SerializeField]
		public float VelocityChangeSpeed { get; private set; }

		[field: SerializeField]
		public float VelocityChangeAcceleration { get; private set; }

		[field: SerializeField]
		public float VelocitySmoothTime { get; private set; }

		[field: SerializeField]
		public float LayerChangeSpeed { get; private set; }

		[field: SerializeField]
		public AnimationStateAssistant AnimationStateAssistant { get; private set; }

		[field: SerializeField]
		public AnimatorEventView AnimatorEventView { get; private set; }

		public float StopMoveThreshold
		{
			get
			{
				return 0f;
			}
		}

		public float StartStopThreshold
		{
			get
			{
				return 0f;
			}
		}

		public float SprintTurnAngle
		{
			get
			{
				return 0f;
			}
		}

		public bool IsStartStopMode
		{
			get
			{
				return false;
			}
		}

		public bool SupportsSprintTurn { get; private set; }

		public bool CanCrossFadeToTurnAroundStop
		{
			get
			{
				return false;
			}
		}

		public Animator Animator
		{
			get
			{
				return null;
			}
		}

		public void ApplyVelocity(float speed, float vx, float vy)
		{
		}

		public void SetMovementInputActive(bool movementInputActive, bool allowStopAnimation)
		{
		}

		public void CrossFadeToTurnAroundStop()
		{
		}

		private void SaveLastVelocity()
		{
		}

		private StopAnimationType GetStopAnimationType()
		{
			return StopAnimationType.None;
		}

		public void SetStartStop(bool isStartStopMode)
		{
		}

		private int GetStopHash(StopAnimationType stopAnimationType, bool rightFootUp, bool isSprinting)
		{
			return 0;
		}

		private void CrossFadeToStop(StopAnimationType stopAnimationType)
		{
		}

		public void SetMoveAnimationSpeed(float speed)
		{
		}

		public void SetSprintTurn(float weight)
		{
		}

		public void SetState(State state)
		{
		}

		public void SetMoveMode(Vector2 moveMode)
		{
		}

		public void SetSprint(float sprint, bool isSprinting)
		{
		}

		public void SetGrenadeSwing(float weight)
		{
		}

		public void SetTurning(bool isLeftSide)
		{
		}

		public void SetProgressTurn(float progress)
		{
		}

		public void SetIsTurning(bool isTurning)
		{
		}

		public void ExitStateTurn()
		{
		}

		public void SetCrouch(float crouch)
		{
		}

		public void SetDeath(bool isInstant, bool inWater)
		{
		}

		public void SetDead(bool isDead)
		{
		}

		public void SetResurrect()
		{
		}

		public float GetLayerWeight(AnimatorId.Layer layer)
		{
			return 0f;
		}

		public void SetLayerWeight(AnimatorId.Layer layer, float weight)
		{
		}

		private void PrepareDeath(bool inWater)
		{
		}

		public void SetItemIndex(int index)
		{
		}

		public void SetProgressUseItem(float progress)
		{
		}

		public void SetMakingItemAction(bool value)
		{
		}

		public void TakeItem()
		{
		}

		public void SetProgressTakeWeapon(float progress)
		{
		}

		public void SetTakingWeapon(bool value)
		{
		}

		public void SetProgressReload(float progress)
		{
		}

		public void SetReload()
		{
		}

		public void ResetReload()
		{
		}

		public void SetReloading(bool isReloading)
		{
		}

		public void SetDriving(int slotIndex, bool hasAnim)
		{
		}

		public void SetStartingEngine(bool isStartingEngine)
		{
		}

		public void ExitStateDriving()
		{
		}

		public void SetSurrendering(bool isSurrendering)
		{
		}

		public void Surrender()
		{
		}

		public void SetSurrenderInstantly()
		{
		}

		public void SetArrestedTrigger(ArrestedEnterState enterState)
		{
		}

		public void SetArrested(bool isArrested)
		{
		}

		public void SetGettingArrested(bool isGettingArrested)
		{
		}

		public void SetGettingLiberated(bool isGettingLiberated)
		{
		}

		public void SetSearchingTrash(bool isSearchingTrash)
		{
		}

		public void SetArrestedImmediately()
		{
		}

		public void StartBecomeRobber()
		{
		}

		public void Loot()
		{
		}

		public void SetProgressLoot(float progress)
		{
		}

		public void SetLooting(bool isLooting)
		{
		}

		public void ToggleKnockout()
		{
		}

		public void StartCarrying(CargoCarryType carryType)
		{
		}

		public void SetCarryingInstantly(CargoCarryType carryType)
		{
		}

		public void SetCargoCarrying(bool isCargoCarrying)
		{
		}

		public void SetCarDriverLookDirection(float carMoveDirectionX, float carMoveDirectionZ)
		{
		}

		public void SetHelicopterDrivingInput(float yaw, float pitch, float roll)
		{
		}

		public void MeleeAttack(int type)
		{
		}

		public void SetProgressMeleeAttack(float progress)
		{
		}

		public void StopMeleeAttack()
		{
		}

		public void SetBreakCollider(bool value)
		{
		}

		public void SetBoxing(bool inBoxingStance)
		{
		}

		public void SetBoxing(float boxingValue)
		{
		}

		public void SetArmedFlag(bool isArmed)
		{
		}

		public void SetArmedWeight(float armed)
		{
		}

		public void SetAim(float y)
		{
		}

		public void SetProgressKnockoutGetDown(float value)
		{
		}

		public void SetProgressKnockoutGetUp(float value)
		{
		}

		public void SetKnockdown(AnimatorId.KnockdownDirection direction)
		{
		}

		public void SetProgressKnockdown(float value)
		{
		}

		public void ExitStateKnockdown()
		{
		}

		public void PlayEmotion(int index)
		{
		}

		public void SetInEmotion(bool inEmotion)
		{
		}

		public void SetProgressEmotion(float progress)
		{
		}

		public void SetIsPolice(bool value)
		{
		}

		public void SetInKnockout(bool inKnockout)
		{
		}

		public bool IsInTransition(AnimatorId.Layer layer)
		{
			return false;
		}

		public void SetUnlocking(bool isUnlocking)
		{
		}

		public void SetCharging(bool isCharging)
		{
		}

		public void SetArrest(bool isArrest)
		{
		}

		public void SetInterruptArresting(bool isInterruptArresting)
		{
		}

		public void SetProgressArresting(float progress)
		{
		}

		public void SetProgressGettingArrested(float progress)
		{
		}

		public void SetProgressGettingLiberated(float progress)
		{
		}

		public void SetReviving(bool isReviving)
		{
		}

		public void SetKnockoutDirection(float x, float z)
		{
		}

		public void SetAfflicted(bool isAfflicted)
		{
		}

		public void SetAfflictionIsSuspended(bool afflictionIsSuspended)
		{
		}

		public void SetRifleInHands(bool isRifleInHands)
		{
		}

		public void SetPistolInHands(bool isPistolInHands)
		{
		}

		public void SetGrenadeWasThrown(bool wasThrown)
		{
		}

		public void Throw()
		{
		}

		public void ClearThrow()
		{
		}

		public void ResetGrenadeSwing()
		{
		}

		public void ResetOnDisposeContent()
		{
		}

		public void SetPutMaskPhase(int phase)
		{
		}

		public void SetPutMaskProgress(float progress)
		{
		}

		public RuntimeAnimatorController GetController()
		{
			return null;
		}

		public void ForcePlay(int id)
		{
		}

		public void ResetTrigger(int id)
		{
		}

		public void SetController(RuntimeAnimatorController controller, int keepStateLayersMask = -1)
		{
		}
	}
}
