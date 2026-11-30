using UnityEngine;
using UnityEngine.Localization;

namespace Game.Battle.Map.MapDistrictName
{
	public class DistrictNameView : MonoBehaviour
	{
		[SerializeField]
		private Transform _transform;

		[field: SerializeField]
		public LocalizedString LocalizedString { get; private set; }

		public Vector3 Position
		{
			get
			{
				//IL_0002: Unknown result type (might be due to invalid IL or missing references)
				//IL_0008: Unknown result type (might be due to invalid IL or missing references)
				return default(Vector3);
			}
		}
	}
}
