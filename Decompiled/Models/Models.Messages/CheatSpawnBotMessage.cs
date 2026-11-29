using System.Collections.Generic;
using System.Numerics;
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

namespace Models.Messages;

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

	public InventoryItemDescription FirstWeaponItem => null;

	public WeaponSkinDescription FirstWeaponSkin => null;

	public InventoryItemDescription SecondWeaponItem => null;

	public WeaponSkinDescription SecondWeaponSkin => null;

	public Vector3 Position => default;

	public float RotationY => 0f;

	public BotFlags Flags => (BotFlags)0uL;

	public PlayerRoleDescription Role => null;

	public CargoDescription Cargo => null;

	public CarDescription Car => null;

	public float CarMaxSpeed => 0f;

	public HelicopterDescription Helicopter => null;

	public float HelicopterTargetHeight => 0f;

	public ClanBattleTeamDescription Team => null;

	public InventoryItemDescription ThrowingItem => null;

	public int DrivePatternDurationInput1 => 0;

	public int DrivePatternDurationInput2 => 0;

	public UnlockBotMode UnlockMode => UnlockBotMode.WithoutLockpick;

	public (int Start, int End) FireDuration => default;

	public (int Start, int End) FireDelay => default;

	public CustomizationInfo CustomizationInfo => null;

	public int TattooGrade => 0;

	public int FTattooGrade => 0;

	public List<BotMoveDirectionInput> BotMoveDirectionInputs => null;

	public CopPresetDescription CopPreset => null;

	public CarUpgradesInfo CarUpgradesInfo => null;

	public override string Type => null;

	public CheatSpawnBotMessage(InventoryItemDescription firstWeaponItem, WeaponSkinDescription firstWeaponSkin, InventoryItemDescription secondWeaponItem, WeaponSkinDescription secondWeaponSkin, Vector3 position, float rotationY, BotFlags flags, PlayerRoleDescription role, CargoDescription cargoDescription, CarDescription car, float carMaxSpeed, HelicopterDescription helicopter, float helicopterTargetHeight, ClanBattleTeamDescription team, InventoryItemDescription throwingItem, int drivePatternDurationInput1, int drivePatternDurationInput2, UnlockBotMode unlockMode, (int Start, int End) fireDuration, (int Start, int End) fireDelay, CustomizationInfo customization, int tattooGrade, int fTattooGrade, List<BotMoveDirectionInput> botMoveDirectionInputs, CopPresetDescription copPreset, CarUpgradesInfo carUpgradesInfo)
	{
	}

	public CheatSpawnBotMessage()
	{
	}
}
