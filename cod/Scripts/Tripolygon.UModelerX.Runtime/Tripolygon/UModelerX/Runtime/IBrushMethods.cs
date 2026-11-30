using System.Collections.Generic;

namespace Tripolygon.UModelerX.Runtime
{
	public interface IBrushMethods
	{
		bool IsBackfaceSelect { get; }

		BrushData GetBrushData();

		void StartModify(int vertexID);

		void RefreshBrushVertices(Dictionary<int, float> newVertices);

		void BrushStart();

		void BrushEnd();
	}
}
