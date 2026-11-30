using System.Runtime.CompilerServices;
using References.Attributes;

namespace Models.References.Character
{
	[BinarySerializable]
	public class BattleCharacterStaminaConfig
	{
		[CompilerGenerated]
		private readonly int _003CWasteSpeedPerSecond_003Ek__BackingField;

		[CompilerGenerated]
		private readonly int _003CRecoverySpeedPerSecond_003Ek__BackingField;

		[CompilerGenerated]
		private readonly long _003CRecoveryDelay_003Ek__BackingField;

		[CompilerGenerated]
		private readonly int _003CDamagePerSecond_003Ek__BackingField;

		[CompilerGenerated]
		private readonly int _003CMaxAmount_003Ek__BackingField;

		public int WasteSpeedPerSecond
		{
			[CompilerGenerated]
			get
			{
				return _003CWasteSpeedPerSecond_003Ek__BackingField;
			}
		}

		public int RecoverySpeedPerSecond
		{
			[CompilerGenerated]
			get
			{
				return _003CRecoverySpeedPerSecond_003Ek__BackingField;
			}
		}

		public long RecoveryDelay
		{
			[CompilerGenerated]
			get
			{
				return _003CRecoveryDelay_003Ek__BackingField;
			}
		}

		public int DamagePerSecond
		{
			[CompilerGenerated]
			get
			{
				return _003CDamagePerSecond_003Ek__BackingField;
			}
		}

		public int MaxAmount
		{
			[CompilerGenerated]
			get
			{
				return _003CMaxAmount_003Ek__BackingField;
			}
		}

		public BattleCharacterStaminaConfig(int wasteSpeedPerSecond, int recoverySpeedPerSecond, long recoveryDelay, int damagePerSecond, int maxAmount)
		{
		}
	}
}
