using System;
using System.Collections.Generic;
using System.Numerics;
using System.Runtime.CompilerServices;
using Framework.Ecs.Message;
using Framework.Replication.Data.List;
using Framework.Replication.Data.Primitive;
using Models.Data;
using Models.Data.Car;
using Models.Models.CarSpawnUpgradesInfo;
using Models.Models.CustomizationModel;
using Models.References.Battle;
using Models.References.Car;
using Models.References.Cargo;
using Models.References.ClanBattle;
using Models.References.Cop;
using Models.References.Helicopter;
using Models.References.Inventory;
using Models.References.Weapon;

namespace Models.Messages
{
	public class CheatSpawnBotMessage : Message
	{
		private readonly IPrimitiveData<InventoryItemDescription> _firstWeaponItem;

		private readonly IPrimitiveData<WeaponSkinDescription> _firstWeaponSkin;

		private readonly IPrimitiveData<InventoryItemDescription> _secondWeaponItem;

		private readonly IPrimitiveData<WeaponSkinDescription> _secondWeaponSkin;

		private readonly IPrimitiveData<InventoryItemDescription> _throwingItem;

		private readonly IPrimitiveData<CargoDescription> _cargoDescription;

		private readonly IPrimitiveData<Vector3> _position;

		private readonly IPrimitiveData<float> _rotationY;

		private readonly IPrimitiveData<long> _flags;

		private readonly IPrimitiveData<PlayerRoleDescription> _role;

		private readonly IPrimitiveData<CarDescription> _car;

		private readonly IPrimitiveData<float> _carMaxSpeed;

		private readonly IPrimitiveData<HelicopterDescription> _helicopter;

		private readonly IPrimitiveData<float> _helicopterTargetHeight;

		private readonly IPrimitiveData<ClanBattleTeamDescription> _team;

		private readonly IPrimitiveData<int> _drivePatternDurationInput1;

		private readonly IPrimitiveData<int> _drivePatternDurationInput2;

		private readonly IPrimitiveData<byte> _unlockMode;

		private readonly IPrimitiveData<int> _fireDurationStart;

		private readonly IPrimitiveData<int> _fireDurationEnd;

		private readonly IPrimitiveData<int> _fireDelayStart;

		private readonly IPrimitiveData<int> _fireDelayEnd;

		private readonly CustomizationData _customization;

		private readonly ListData<BotMoveDirectionInputData> _botMoveDirectionInputsData;

		private readonly IPrimitiveData<CopPresetDescription> _copPreset;

		private readonly CarUpgradesSlotsData _carUpgradesSlots;

		public InventoryItemDescription FirstWeaponItem
		{
			get
			{
				return null;
			}
		}

		public WeaponSkinDescription FirstWeaponSkin
		{
			get
			{
				return null;
			}
		}

		public InventoryItemDescription SecondWeaponItem
		{
			get
			{
				return null;
			}
		}

		public WeaponSkinDescription SecondWeaponSkin
		{
			get
			{
				return null;
			}
		}

		public Vector3 Position
		{
			get
			{
				return default(Vector3);
			}
		}

		public float RotationY
		{
			get
			{
				return 0f;
			}
		}

		public BotFlags Flags
		{
			get
			{
				return (BotFlags)0uL;
			}
		}

		public PlayerRoleDescription Role
		{
			get
			{
				return null;
			}
		}

		public CargoDescription Cargo
		{
			get
			{
				return null;
			}
		}

		public CarDescription Car
		{
			get
			{
				return null;
			}
		}

		public float CarMaxSpeed
		{
			get
			{
				return 0f;
			}
		}

		public HelicopterDescription Helicopter
		{
			get
			{
				return null;
			}
		}

		public float HelicopterTargetHeight
		{
			get
			{
				return 0f;
			}
		}

		public ClanBattleTeamDescription Team
		{
			get
			{
				return null;
			}
		}

		public InventoryItemDescription ThrowingItem
		{
			get
			{
				return null;
			}
		}

		public int DrivePatternDurationInput1
		{
			get
			{
				return 0;
			}
		}

		public int DrivePatternDurationInput2
		{
			get
			{
				return 0;
			}
		}

		public UnlockBotMode UnlockMode
		{
			get
			{
				return UnlockBotMode.WithoutLockpick;
			}
		}

		[TupleElementNames(new string[] { "Start", "End" })]
		public ValueTuple<int, int> FireDuration
		{
			get
			{
				return default(ValueTuple<int, int>);
			}
		}

		[TupleElementNames(new string[] { "Start", "End" })]
		public ValueTuple<int, int> FireDelay
		{
			get
			{
				return default(ValueTuple<int, int>);
			}
		}

		public CustomizationInfo CustomizationInfo
		{
			get
			{
				return null;
			}
		}

		public int TattooGrade
		{
			get
			{
				return 0;
			}
		}

		public int FTattooGrade
		{
			get
			{
				return 0;
			}
		}

		public List<BotMoveDirectionInput> BotMoveDirectionInputs
		{
			get
			{
				return null;
			}
		}

		public CopPresetDescription CopPreset
		{
			get
			{
				return null;
			}
		}

		public CarUpgradesInfo CarUpgradesInfo
		{
			get
			{
				return null;
			}
		}

		public override string Type
		{
			get
			{
				return null;
			}
		}

		public CheatSpawnBotMessage(InventoryItemDescription firstWeaponItem, WeaponSkinDescription firstWeaponSkin, InventoryItemDescription secondWeaponItem, WeaponSkinDescription secondWeaponSkin, Vector3 position, float rotationY, BotFlags flags, PlayerRoleDescription role, CargoDescription cargoDescription, CarDescription car, float carMaxSpeed, HelicopterDescription helicopter, float helicopterTargetHeight, ClanBattleTeamDescription team, InventoryItemDescription throwingItem, int drivePatternDurationInput1, int drivePatternDurationInput2, UnlockBotMode unlockMode, [TupleElementNames(new string[] { "Start", "End" })] ValueTuple<int, int> fireDuration, [TupleElementNames(new string[] { "Start", "End" })] ValueTuple<int, int> fireDelay, CustomizationInfo customization, int tattooGrade, int fTattooGrade, List<BotMoveDirectionInput> botMoveDirectionInputs, CopPresetDescription copPreset, CarUpgradesInfo carUpgradesInfo)
		{
		}

		public CheatSpawnBotMessage()
		{
		}
	}
}
