using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Models.MathUtils;

namespace Models.References.Interact
{
	public sealed class AreasInteractDescription : InteractDescription
	{
		[CompilerGenerated]
		private readonly IReadOnlyList<OBB> _003CAreas_003Ek__BackingField;

		public IReadOnlyList<OBB> Areas
		{
			[CompilerGenerated]
			get
			{
				return _003CAreas_003Ek__BackingField;
			}
		}

		public AreasInteractDescription(IReadOnlyList<OBB> areas)
		{
		}
	}
}
