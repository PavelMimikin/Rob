using System;
using System.Runtime.CompilerServices;
using Models.Utils.EnumItem;
using References.Attributes;

namespace Models.References.Character.Customizer
{
	[BinarySerializable]
	public class CharacterBeardDescription : MyEnumItem
	{
		[CompilerGenerated]
		private readonly Func<CharacterSexDescription> _003CSexDescriptionFunc_003Ek__BackingField;

		[CompilerGenerated]
		private readonly bool _003CIsHidden_003Ek__BackingField;

		[CompilerGenerated]
		private readonly bool _003CNoBeard_003Ek__BackingField;

		public Func<CharacterSexDescription> SexDescriptionFunc
		{
			[CompilerGenerated]
			get
			{
				return _003CSexDescriptionFunc_003Ek__BackingField;
			}
		}

		public CharacterSexDescription SexDescription
		{
			get
			{
				return null;
			}
		}

		public bool IsHidden
		{
			[CompilerGenerated]
			get
			{
				return _003CIsHidden_003Ek__BackingField;
			}
		}

		public bool NoBeard
		{
			[CompilerGenerated]
			get
			{
				return _003CNoBeard_003Ek__BackingField;
			}
		}

		public CharacterBeardDescription(string id, int index, Func<CharacterSexDescription> sexDescriptionFunc, bool isHidden, bool noBeard)
			: base(null, 0)
		{
		}
	}
}
