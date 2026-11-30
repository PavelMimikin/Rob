using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.Localization;

namespace Game.Battle.Map.MapDistrictName
{
	public class MapDistrictNameModel
	{
		[CompilerGenerated]
		private readonly Vector3 _003CPosition_003Ek__BackingField;

		[CompilerGenerated]
		private readonly LocalizedString _003CLocalizedString_003Ek__BackingField;

		public Vector3 Position
		{
			[CompilerGenerated]
			get
			{
				//IL_0001: Unknown result type (might be due to invalid IL or missing references)
				return _003CPosition_003Ek__BackingField;
			}
		}

		public LocalizedString LocalizedString
		{
			[CompilerGenerated]
			get
			{
				return _003CLocalizedString_003Ek__BackingField;
			}
		}

		public MapDistrictNameModel(Vector3 position, LocalizedString localizedString)
		{
		}
	}
}
