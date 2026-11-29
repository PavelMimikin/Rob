using System;
using System.Collections.Generic;
using Models.References.Battle;
using References.Attributes;

namespace Models.References.RobberAuthority;

[BinarySerializable]
public class RobberAuthorityPointsConfig
{
	public IReadOnlyList<int> StealItemPoints { get; }

	public IReadOnlyList<int> UnlockObjectPoints { get; }

	public IReadOnlyList<int> UnlockContainerPoints { get; }

	public IReadOnlyList<int> BreakColliderPoints { get; }

	public IReadOnlyList<int> LootNodePoints { get; }

	public IReadOnlyList<int> HackSecurityPanelPoints { get; }

	public IReadOnlyList<int> BreakCameraPoints { get; }

	public IReadOnlyList<int> InterruptArrestingPoints { get; }

	public Lazy<IReadOnlyDictionary<PlayerRoleDescription, IReadOnlyList<int>>> DamagePoints { get; }

	public Lazy<IReadOnlyDictionary<PlayerRoleDescription, IReadOnlyList<int>>> KillPoints { get; }

	public IReadOnlyList<int> ShotPoints { get; }

	public IReadOnlyList<int> FragExplosionPoints { get; }

	public Lazy<IReadOnlyDictionary<PlayerRoleDescription, IReadOnlyList<int>>> KnockoutPoints { get; }

	public IReadOnlyList<float> SalePointModifiers { get; }

	public IReadOnlyList<float> CargoExchangePointsModifiers { get; }

	public IReadOnlyList<float> ResolveEventPointModifiers { get; }

	public IReadOnlyList<int> SetDrillPoints { get; }

	public IReadOnlyList<int> BreachTrunkPoints { get; }

	public IReadOnlyList<int> ChargeCumulativeItemPoints { get; }

	public IReadOnlyList<int> GetAccessPoints { get; }

	public Func<RobberAuthorityLevelDescription> InitialLevelFunc { get; }

	public RobberAuthorityLevelDescription InitialLevel => null;

	public Lazy<IReadOnlyDictionary<int, RobberAuthorityLevelDescription>> StartLevelByPartySizeLazy { get; }

	public IReadOnlyDictionary<int, RobberAuthorityLevelDescription> StartLevelByPartySize => null;

	public RobberAuthorityPointsConfig(IReadOnlyList<int> stealItemPoints, IReadOnlyList<int> unlockObjectPoints, IReadOnlyList<int> unlockContainerPoints, IReadOnlyList<int> breakColliderPoints, IReadOnlyList<int> lootNodePoints, IReadOnlyList<int> hackSecurityPanelPoints, IReadOnlyList<int> breakCameraPoints, IReadOnlyList<int> interruptArrestingPoints, Lazy<IReadOnlyDictionary<PlayerRoleDescription, IReadOnlyList<int>>> damagePoints, Lazy<IReadOnlyDictionary<PlayerRoleDescription, IReadOnlyList<int>>> killPoints, IReadOnlyList<int> shotPoints, IReadOnlyList<int> fragExplosionPoints, Lazy<IReadOnlyDictionary<PlayerRoleDescription, IReadOnlyList<int>>> knockoutPoints, IReadOnlyList<float> salePointModifiers, IReadOnlyList<float> cargoExchangePointsModifiers, IReadOnlyList<float> resolveEventPointModifiers, IReadOnlyList<int> setDrillPoints, IReadOnlyList<int> breachTrunkPoints, IReadOnlyList<int> chargeCumulativeItemPoints, IReadOnlyList<int> getAccessPoints, Func<RobberAuthorityLevelDescription> initialLevelFunc, Lazy<IReadOnlyDictionary<int, RobberAuthorityLevelDescription>> startLevelByPartySizeLazy)
	{
	}
}
