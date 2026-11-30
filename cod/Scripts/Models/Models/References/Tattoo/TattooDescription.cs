using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Models.Utils.EnumItem;
using References.Attributes;

namespace Models.References.Tattoo
{
	[BinarySerializable]
	public class TattooDescription : MyEnumItem
	{
		[CompilerGenerated]
		private readonly IReadOnlyList<int> _003CGradeImprisonmentYears_003Ek__BackingField;

		[CompilerGenerated]
		private readonly bool _003CIsAvailable_003Ek__BackingField;

		[CompilerGenerated]
		private readonly bool _003CIsHidden_003Ek__BackingField;

		[CompilerGenerated]
		private readonly bool _003CNoTattoo_003Ek__BackingField;

		public IReadOnlyList<int> GradeImprisonmentYears
		{
			[CompilerGenerated]
			get
			{
				return _003CGradeImprisonmentYears_003Ek__BackingField;
			}
		}

		public bool IsAvailable
		{
			[CompilerGenerated]
			get
			{
				return _003CIsAvailable_003Ek__BackingField;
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

		public bool NoTattoo
		{
			[CompilerGenerated]
			get
			{
				return _003CNoTattoo_003Ek__BackingField;
			}
		}

		public int MaxGrade
		{
			get
			{
				return 0;
			}
		}

		public TattooDescription(string id, int index, bool isAvailable, bool isHidden, IReadOnlyList<int> gradeImprisonmentYears, bool noTattoo)
			: base(null, 0)
		{
		}
	}
}
