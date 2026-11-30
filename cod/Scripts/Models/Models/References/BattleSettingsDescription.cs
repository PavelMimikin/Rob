using System;
using System.Runtime.CompilerServices;
using Models.References.Battle;
using Models.References.Location;
using Models.Utils.EnumItem;
using References.Attributes;

namespace Models.References
{
	[BinarySerializable]
	public class BattleSettingsDescription : MyEnumItem
	{
		[CompilerGenerated]
		private readonly Func<LocationCharacterSlotsDescription> _003CCharacterSlotsFunc_003Ek__BackingField;

		[CompilerGenerated]
		private readonly Func<PlayerRoleDescription> _003CStartRoleFunc_003Ek__BackingField;

		[CompilerGenerated]
		private readonly int _003CMaxCopsCount_003Ek__BackingField;

		public Func<LocationCharacterSlotsDescription> CharacterSlotsFunc
		{
			[CompilerGenerated]
			get
			{
				return _003CCharacterSlotsFunc_003Ek__BackingField;
			}
		}

		public LocationCharacterSlotsDescription CharacterSlots
		{
			get
			{
				return null;
			}
		}

		public Func<PlayerRoleDescription> StartRoleFunc
		{
			[CompilerGenerated]
			get
			{
				return _003CStartRoleFunc_003Ek__BackingField;
			}
		}

		public PlayerRoleDescription StartRole
		{
			get
			{
				return null;
			}
		}

		public int MaxCopsCount
		{
			[CompilerGenerated]
			get
			{
				return _003CMaxCopsCount_003Ek__BackingField;
			}
		}

		public BattleSettingsDescription(string id, int index, Func<LocationCharacterSlotsDescription> characterSlotsFunc, Func<PlayerRoleDescription> startRoleFunc, int maxCopsCount)
			: base(null, 0)
		{
		}
	}
}
