using System.Collections.Generic;
using System.Text;
using UnityEngine;

namespace Game.Battle.EntityModel.Player.Debug
{
	public class DebugEntityLabelBoard
	{
		private const float DistanceFadeStart = 0.5f;

		private const float ConeFadeStart = 0.6f;

		private const float LabelHeight = 0.2f;

		private readonly List<DebugEntityLabel> _labels;

		private readonly HashSet<int> _claimedIds;

		private readonly StringBuilder _builder;

		private readonly GUIStyle _style;

		public IReadOnlyList<DebugEntityLabel> Labels
		{
			get
			{
				return null;
			}
		}

		public void Clear()
		{
		}

		public bool IsClaimed(int id)
		{
			return false;
		}

		public void Claim(int id)
		{
		}

		public DebugEntityLabel Begin(DebugEntityLabelCategory category, string title, Vector3 position)
		{
			return null;
		}

		public void Flush(Vector3 cameraPosition, Vector3 cameraForward, float maxDistance, float coneHalfAngle)
		{
		}

		private void DrawLabel(DebugEntityLabel label, float alpha)
		{
		}

		private void AppendLabel(DebugEntityLabel label, float alpha)
		{
		}
	}
}
