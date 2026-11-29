using System.Runtime.CompilerServices;
using Core;
using Models.References.Plot;
using UnityEngine;

namespace Game.Battle.EntityModel.Plot;

public class PlotSchemeViewDescriptions : ViewDescriptions<PlotSchemeDescription, PlotSchemeViewDescription>
{
	[field: SerializeField]
	public Vector3 BuilderConstructionSlotsPositionOffset
	{
		[CompilerGenerated]
		get
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			return field;
		}
		[CompilerGenerated]
		private set
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			field = value;
		}
	}

	private void OnValidate()
	{
	}
}
