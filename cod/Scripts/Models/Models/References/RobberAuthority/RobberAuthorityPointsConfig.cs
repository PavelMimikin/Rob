using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Models.References.Battle;
using References.Attributes;

namespace Models.References.RobberAuthority
{
	[BinarySerializable]
	public class RobberAuthorityPointsConfig
	{
		[CompilerGenerated]
		private readonly IReadOnlyList<int> _003CStealItemPoints_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IReadOnlyList<int> _003CUnlockObjectPoints_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IReadOnlyList<int> _003CUnlockContainerPoints_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IReadOnlyList<int> _003CBreakColliderPoints_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IReadOnlyList<int> _003CLootNodePoints_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IReadOnlyList<int> _003CHackSecurityPanelPoints_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IReadOnlyList<int> _003CBreakCameraPoints_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IReadOnlyList<int> _003CInterruptArrestingPoints_003Ek__BackingField;

		[CompilerGenerated]
		private readonly Lazy<IReadOnlyDictionary<PlayerRoleDescription, IReadOnlyList<int>>> _003CDamagePoints_003Ek__BackingField;

		[CompilerGenerated]
		private readonly Lazy<IReadOnlyDictionary<PlayerRoleDescription, IReadOnlyList<int>>> _003CKillPoints_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IReadOnlyList<int> _003CShotPoints_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IReadOnlyList<int> _003CFragExplosionPoints_003Ek__BackingField;

		[CompilerGenerated]
		private readonly Lazy<IReadOnlyDictionary<PlayerRoleDescription, IReadOnlyList<int>>> _003CKnockoutPoints_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IReadOnlyList<float> _003CSalePointModifiers_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IReadOnlyList<float> _003CCargoExchangePointsModifiers_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IReadOnlyList<float> _003CResolveEventPointModifiers_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IReadOnlyList<int> _003CSetDrillPoints_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IReadOnlyList<int> _003CBreachTrunkPoints_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IReadOnlyList<int> _003CChargeCumulativeItemPoints_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IReadOnlyList<int> _003CGetAccessPoints_003Ek__BackingField;

		[CompilerGenerated]
		private readonly Func<RobberAuthorityLevelDescription> _003CInitialLevelFunc_003Ek__BackingField;

		[CompilerGenerated]
		private readonly Lazy<IReadOnlyDictionary<int, RobberAuthorityLevelDescription>> _003CStartLevelByPartySizeLazy_003Ek__BackingField;

		public IReadOnlyList<int> StealItemPoints
		{
			[CompilerGenerated]
			get
			{
				return _003CStealItemPoints_003Ek__BackingField;
			}
		}

		public IReadOnlyList<int> UnlockObjectPoints
		{
			[CompilerGenerated]
			get
			{
				return _003CUnlockObjectPoints_003Ek__BackingField;
			}
		}

		public IReadOnlyList<int> UnlockContainerPoints
		{
			[CompilerGenerated]
			get
			{
				return _003CUnlockContainerPoints_003Ek__BackingField;
			}
		}

		public IReadOnlyList<int> BreakColliderPoints
		{
			[CompilerGenerated]
			get
			{
				return _003CBreakColliderPoints_003Ek__BackingField;
			}
		}

		public IReadOnlyList<int> LootNodePoints
		{
			[CompilerGenerated]
			get
			{
				return _003CLootNodePoints_003Ek__BackingField;
			}
		}

		public IReadOnlyList<int> HackSecurityPanelPoints
		{
			[CompilerGenerated]
			get
			{
				return _003CHackSecurityPanelPoints_003Ek__BackingField;
			}
		}

		public IReadOnlyList<int> BreakCameraPoints
		{
			[CompilerGenerated]
			get
			{
				return _003CBreakCameraPoints_003Ek__BackingField;
			}
		}

		public IReadOnlyList<int> InterruptArrestingPoints
		{
			[CompilerGenerated]
			get
			{
				return _003CInterruptArrestingPoints_003Ek__BackingField;
			}
		}

		public Lazy<IReadOnlyDictionary<PlayerRoleDescription, IReadOnlyList<int>>> DamagePoints
		{
			[CompilerGenerated]
			get
			{
				return _003CDamagePoints_003Ek__BackingField;
			}
		}

		public Lazy<IReadOnlyDictionary<PlayerRoleDescription, IReadOnlyList<int>>> KillPoints
		{
			[CompilerGenerated]
			get
			{
				return _003CKillPoints_003Ek__BackingField;
			}
		}

		public IReadOnlyList<int> ShotPoints
		{
			[CompilerGenerated]
			get
			{
				return _003CShotPoints_003Ek__BackingField;
			}
		}

		public IReadOnlyList<int> FragExplosionPoints
		{
			[CompilerGenerated]
			get
			{
				return _003CFragExplosionPoints_003Ek__BackingField;
			}
		}

		public Lazy<IReadOnlyDictionary<PlayerRoleDescription, IReadOnlyList<int>>> KnockoutPoints
		{
			[CompilerGenerated]
			get
			{
				return _003CKnockoutPoints_003Ek__BackingField;
			}
		}

		public IReadOnlyList<float> SalePointModifiers
		{
			[CompilerGenerated]
			get
			{
				return _003CSalePointModifiers_003Ek__BackingField;
			}
		}

		public IReadOnlyList<float> CargoExchangePointsModifiers
		{
			[CompilerGenerated]
			get
			{
				return _003CCargoExchangePointsModifiers_003Ek__BackingField;
			}
		}

		public IReadOnlyList<float> ResolveEventPointModifiers
		{
			[CompilerGenerated]
			get
			{
				return _003CResolveEventPointModifiers_003Ek__BackingField;
			}
		}

		public IReadOnlyList<int> SetDrillPoints
		{
			[CompilerGenerated]
			get
			{
				return _003CSetDrillPoints_003Ek__BackingField;
			}
		}

		public IReadOnlyList<int> BreachTrunkPoints
		{
			[CompilerGenerated]
			get
			{
				return _003CBreachTrunkPoints_003Ek__BackingField;
			}
		}

		public IReadOnlyList<int> ChargeCumulativeItemPoints
		{
			[CompilerGenerated]
			get
			{
				return _003CChargeCumulativeItemPoints_003Ek__BackingField;
			}
		}

		public IReadOnlyList<int> GetAccessPoints
		{
			[CompilerGenerated]
			get
			{
				return _003CGetAccessPoints_003Ek__BackingField;
			}
		}

		public Func<RobberAuthorityLevelDescription> InitialLevelFunc
		{
			[CompilerGenerated]
			get
			{
				return _003CInitialLevelFunc_003Ek__BackingField;
			}
		}

		public RobberAuthorityLevelDescription InitialLevel
		{
			get
			{
				return null;
			}
		}

		public Lazy<IReadOnlyDictionary<int, RobberAuthorityLevelDescription>> StartLevelByPartySizeLazy
		{
			[CompilerGenerated]
			get
			{
				return _003CStartLevelByPartySizeLazy_003Ek__BackingField;
			}
		}

		public IReadOnlyDictionary<int, RobberAuthorityLevelDescription> StartLevelByPartySize
		{
			get
			{
				return null;
			}
		}

		public RobberAuthorityPointsConfig(IReadOnlyList<int> stealItemPoints, IReadOnlyList<int> unlockObjectPoints, IReadOnlyList<int> unlockContainerPoints, IReadOnlyList<int> breakColliderPoints, IReadOnlyList<int> lootNodePoints, IReadOnlyList<int> hackSecurityPanelPoints, IReadOnlyList<int> breakCameraPoints, IReadOnlyList<int> interruptArrestingPoints, Lazy<IReadOnlyDictionary<PlayerRoleDescription, IReadOnlyList<int>>> damagePoints, Lazy<IReadOnlyDictionary<PlayerRoleDescription, IReadOnlyList<int>>> killPoints, IReadOnlyList<int> shotPoints, IReadOnlyList<int> fragExplosionPoints, Lazy<IReadOnlyDictionary<PlayerRoleDescription, IReadOnlyList<int>>> knockoutPoints, IReadOnlyList<float> salePointModifiers, IReadOnlyList<float> cargoExchangePointsModifiers, IReadOnlyList<float> resolveEventPointModifiers, IReadOnlyList<int> setDrillPoints, IReadOnlyList<int> breachTrunkPoints, IReadOnlyList<int> chargeCumulativeItemPoints, IReadOnlyList<int> getAccessPoints, Func<RobberAuthorityLevelDescription> initialLevelFunc, Lazy<IReadOnlyDictionary<int, RobberAuthorityLevelDescription>> startLevelByPartySizeLazy)
		{
		}
	}
}
