namespace Game.Battle.Entities.Shared
{
	public static class AnimatorId
	{
		public enum Layer
		{
			Movement = 0,
			Arms = 1,
			Action = 2,
			ActionUpperBody = 3
		}

		public enum KnockdownDirection
		{
			Forward = 0,
			Backward = 1
		}

		public enum State
		{
			HideUsableItemInHands = 0,
			Emotion = 1,
			Empty = 2,
			Reload = 3,
			HideWeaponInHands = 4,
			GroundedStatePostCast = 5,
			SuspendGrenadeAffliction = 6,
			HideCargoInHands = 7,
			BreakCollider = 8,
			StartStopMovement = 9,
			MeleeAttack = 10
		}

		public enum Event : byte
		{
			Enter = 1,
			Exit = 2,
			Update = 3,
			Punch = 10,
			ReloadIKAnimation = 11,
			ReloadPostCastSound = 12
		}

		public static readonly int Ground;

		public static readonly int FreeFall;

		public static readonly int Jump;

		public static readonly int Death;

		public static readonly int IsDead;

		public static readonly int Resurrect;

		public static readonly int Reload;

		public static readonly int IsReloading;

		public static readonly int ProgressReload;

		public static readonly int Crouch;

		public static readonly int RightTurn;

		public static readonly int LeftTurn;

		public static readonly int ProgressTurn;

		public static readonly int ExitStateTurn;

		public static readonly int IsTurning;

		public static readonly int TakeItem;

		public static readonly int ProgressTakeItem;

		public static readonly int IsTakingItem;

		public static readonly int ProgressUseItem;

		public static readonly int IsUsingItem;

		public static readonly int GrenadeWasThrown;

		public static readonly int ThrowGrenade;

		public static readonly int Driving;

		public static readonly int CarDrive;

		public static readonly int ExitStateDriving;

		public static readonly int CarSitIndex;

		public static readonly int CarSkipCloseDoor;

		public static readonly int CarIsDriving;

		public static readonly int IsStartingCarEngine;

		public static readonly int VehicleInputX;

		public static readonly int VehicleInputY;

		public static readonly int VehicleInputZ;

		public static readonly int MeleeAttack;

		public static readonly int MeleeAttackType;

		public static readonly int IsBreakCollider;

		public static readonly int ProgressMeleeAttack;

		public static readonly int ExitStateMeleeAttack;

		public static readonly int IsBoxing;

		public static readonly int Boxing;

		public static readonly int IsArmed;

		public static readonly int Armed;

		public static readonly int AimY;

		public static readonly int IsFiring;

		public static readonly int Sprint;

		public static readonly int SprintTurn;

		public static readonly int SprintTurnSpeed;

		public static readonly int SupportsSprintTurn;

		public static readonly int IsSprinting;

		public static readonly int GrenadeSwing;

		public static readonly int IsSwimming;

		public static readonly int ItemIndex;

		public static readonly int MoveModeX;

		public static readonly int MoveModeY;

		public static readonly int MoveSpeed;

		public static readonly int MoveAnimationSpeed;

		public static readonly int VelocityX;

		public static readonly int VelocityY;

		public static readonly int LastVelocityX;

		public static readonly int LastVelocityY;

		public static readonly int CustomizeAction;

		public static readonly int CustomizeActionIndex;

		public static readonly int Surrender;

		public static readonly int IsSurrendering;

		public static readonly int SurrenderState;

		public static readonly int ProgressGettingArrested;

		public static readonly int ProgressLiberation;

		public static readonly int Arrest;

		public static readonly int ArrestFromKnockout;

		public static readonly int ArrestAnimation;

		public static readonly int IsArrested;

		public static readonly int IsGettingArrested;

		public static readonly int IsGettingLiberated;

		public static readonly int MaskPutOnStart;

		public static readonly int MaskPutOnProgress;

		public static readonly int MaskPutOnPhase;

		public static readonly int Loot;

		public static readonly int ProgressLoot;

		public static readonly int IsLooting;

		public static readonly int InKnockout;

		public static readonly int Knockout;

		public static readonly int ProgressKnockoutGetDown;

		public static readonly int ProgressKnockoutGetUp;

		public static readonly int Knockdown;

		public static readonly int KnockdownProgress;

		public static readonly int ExitKnockdown;

		public static readonly int KnockdownDirectionIndex;

		public static readonly int CargoCarrying;

		public static readonly int CargoIndex;

		public static readonly int Cargo;

		public static readonly int Emotion;

		public static readonly int EmotionIndex;

		public static readonly int InEmotion;

		public static readonly int ProgressEmotion;

		public static readonly int EmptyState;

		public static readonly int IsPolice;

		public static readonly int IsUnlocking;

		public static readonly int IsCharging;

		public static readonly int IsReviving;

		public static readonly int IsArrest;

		public static readonly int IsInterruptArresting;

		public static readonly int ProgressArresting;

		public static readonly int KnockoutX;

		public static readonly int KnockoutY;

		public static readonly int IsAfflicted;

		public static readonly int AfflictionIsSuspended;

		public static readonly int RifleInHands;

		public static readonly int PistolInHands;

		public static readonly int RightFootUp;

		public static readonly int MovementInputActive;

		public static readonly int StopPhase;

		public static readonly int Start;

		public static readonly int StopRU;

		public static readonly int StopLU;

		public static readonly int StopSprintRU;

		public static readonly int StopSprintLU;

		public static readonly int Movement;

		public static readonly int Idle;

		public static readonly int MovementHandsUp;

		public static readonly int IdleHandsUp;

		public static readonly int StopHandsUpRU;

		public static readonly int StopHandsUpLU;

		public static readonly int StartStopMode;

		public static readonly int KnockoutToArrested;

		public static readonly int KnockoutGetUp;

		public static readonly int Crouch_KnockoutIn;

		public static readonly int KnockoutIn;

		public static readonly int IsSearchingTrash;

		public static readonly int Falling;
	}
}
