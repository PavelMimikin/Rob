using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.Localization;

namespace Game.Battle.Map.MapDistrictName;

public class MapDistrictNameModel
{
	public Vector3 Position
	{
		[CompilerGenerated]
		get
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			return field;
		}
	}

	public LocalizedString LocalizedString { get; }

	public MapDistrictNameModel(Vector3 position, LocalizedString localizedString)
	{
	}
}
