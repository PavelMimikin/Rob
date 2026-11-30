using System.Collections.Generic;

namespace UnityEngine.Rendering.Universal
{
	internal class PolyNode
	{
		internal PolyNode m_Parent;

		internal List<IntPoint> m_polygon;

		internal int m_Index;

		internal JoinTypes m_jointype;

		internal EndTypes m_endtype;

		internal List<PolyNode> m_Childs;

		public int ChildCount
		{
			get
			{
				return 0;
			}
		}

		public List<IntPoint> Contour
		{
			get
			{
				return null;
			}
		}

		public List<PolyNode> Childs
		{
			get
			{
				return null;
			}
		}

		public PolyNode Parent
		{
			get
			{
				return null;
			}
		}

		public bool IsHole
		{
			get
			{
				return false;
			}
		}

		public bool IsOpen { get; set; }

		private bool IsHoleNode()
		{
			return false;
		}

		internal void AddChild(PolyNode Child)
		{
		}

		public PolyNode GetNext()
		{
			return null;
		}

		internal PolyNode GetNextSiblingUp()
		{
			return null;
		}
	}
}
