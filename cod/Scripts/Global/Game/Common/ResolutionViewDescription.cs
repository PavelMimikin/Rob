using System.Collections.Generic;
using UnityEngine;

namespace Game.Common
{
	[CreateAssetMenu(fileName = "ResolutionViewDescription", menuName = "ScriptableObjects/ResolutionViewDescription", order = 0)]
	public class ResolutionViewDescription : ScriptableObject, ISerializationCallbackReceiver
	{
		[SerializeField]
		private List<Vector2Int> _resolutions;

		private readonly Dictionary<string, Vector2Int> _resolutionsDict;

		public string GetDefaultResolution(int width, int height)
		{
			return null;
		}

		public Vector2Int GetResolution(string id)
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0008: Unknown result type (might be due to invalid IL or missing references)
			return default(Vector2Int);
		}

		public bool HasResolution(string id)
		{
			return false;
		}

		public string ConvertToId(Vector2Int resolution)
		{
			return null;
		}

		public string[] ConvertToValues()
		{
			return null;
		}

		public void OnBeforeSerialize()
		{
		}

		public void OnAfterDeserialize()
		{
		}
	}
}
