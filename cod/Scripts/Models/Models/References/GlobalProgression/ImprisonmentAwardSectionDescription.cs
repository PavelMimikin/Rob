using System.Collections.Generic;
using System.Runtime.CompilerServices;
using References.Attributes;

namespace Models.References.GlobalProgression
{
	[BinarySerializable]
	public class ImprisonmentAwardSectionDescription
	{
		[CompilerGenerated]
		private readonly int _003CRequiredImprisonmentYears_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IReadOnlyList<ImprisonmentAwardItemDescription> _003CItemsList_003Ek__BackingField;

		public int RequiredImprisonmentYears
		{
			[CompilerGenerated]
			get
			{
				return _003CRequiredImprisonmentYears_003Ek__BackingField;
			}
		}

		public IReadOnlyList<ImprisonmentAwardItemDescription> ItemsList
		{
			[CompilerGenerated]
			get
			{
				return _003CItemsList_003Ek__BackingField;
			}
		}

		public ImprisonmentAwardSectionDescription(int requiredImprisonmentYears, IReadOnlyList<ImprisonmentAwardItemDescription> itemsList)
		{
		}
	}
}
