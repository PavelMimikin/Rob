using System;
using UnityEngine;

namespace Tripolygon.UModelerX.Runtime
{
	public struct EdLoopHelper
	{
		public EdMesh edMesh;

		public int loopID;

		public bool IsAlive
		{
			get
			{
				return false;
			}
		}

		[Obsolete("멀티UV 이전 코드")]
		public Vector2 UV
		{
			get
			{
				//IL_0002: Unknown result type (might be due to invalid IL or missing references)
				//IL_0008: Unknown result type (might be due to invalid IL or missing references)
				return default(Vector2);
			}
		}

		public int VertexID
		{
			get
			{
				return 0;
			}
			set
			{
			}
		}

		[Obsolete("멀티UV 이전 코드")]
		public int UVID
		{
			get
			{
				return 0;
			}
			set
			{
			}
		}

		public Vector3 VertexPos
		{
			get
			{
				//IL_0002: Unknown result type (might be due to invalid IL or missing references)
				//IL_0008: Unknown result type (might be due to invalid IL or missing references)
				return default(Vector3);
			}
		}

		public Color VertexColor
		{
			get
			{
				//IL_0002: Unknown result type (might be due to invalid IL or missing references)
				//IL_0008: Unknown result type (might be due to invalid IL or missing references)
				return default(Color);
			}
		}

		public int EdgeID
		{
			get
			{
				return 0;
			}
			set
			{
			}
		}

		public int FaceID
		{
			get
			{
				return 0;
			}
			set
			{
			}
		}

		public int FaceHoleID
		{
			get
			{
				return 0;
			}
			set
			{
			}
		}

		public int RadialPrevID
		{
			get
			{
				return 0;
			}
			set
			{
			}
		}

		public int RadialNextID
		{
			get
			{
				return 0;
			}
			set
			{
			}
		}

		public int LoopPrevID
		{
			get
			{
				return 0;
			}
			set
			{
			}
		}

		public int LoopNextID
		{
			get
			{
				return 0;
			}
			set
			{
			}
		}

		public EdMesh GetEdMesh()
		{
			return null;
		}

		public int GetID()
		{
			return 0;
		}

		public EdLoopHelper(EdMesh inEdMesh, int inLoopID)
		{
			edMesh = null;
			loopID = 0;
		}

		public void Init(EdMesh inEdMesh, int inLoopID)
		{
		}

		public EdLoop GetLoop()
		{
			return default(EdLoop);
		}

		public Vector2 GetUV(int uvChannel)
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0008: Unknown result type (might be due to invalid IL or missing references)
			return default(Vector2);
		}

		public Vector2 GetPrevUV(int uvChannel)
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0008: Unknown result type (might be due to invalid IL or missing references)
			return default(Vector2);
		}

		public Vector2 GetNextUV(int uvChannel)
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0008: Unknown result type (might be due to invalid IL or missing references)
			return default(Vector2);
		}

		public int GetUVID(int uvChannel)
		{
			return 0;
		}

		public void SetUVID(int uvID, int uvChannel)
		{
		}

		public int GetPrevLoopUVID(int uvChannel)
		{
			return 0;
		}

		public Vector2 GetPrevLoopUV(int uvChannel)
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0008: Unknown result type (might be due to invalid IL or missing references)
			return default(Vector2);
		}

		public void BuildRadialCycle(int inEdgeID)
		{
		}

		public int GetPrevLoopVertexID()
		{
			return 0;
		}

		public Vector3 GetPrevLoopVertexPos()
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0008: Unknown result type (might be due to invalid IL or missing references)
			return default(Vector3);
		}

		public int GetNextLoopVertexID()
		{
			return 0;
		}

		public Vector3 GetNextLoopVertexPos()
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0008: Unknown result type (might be due to invalid IL or missing references)
			return default(Vector3);
		}

		public int GetNextLoopEdgeID()
		{
			return 0;
		}

		public int GetPrevLoopEdgeID()
		{
			return 0;
		}

		[Obsolete("멀티UV 이전 코드")]
		public int GetPrevLoopUVID()
		{
			return 0;
		}

		[Obsolete("멀티UV 이전 코드")]
		public Vector2 GetPrevLoopUV()
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0008: Unknown result type (might be due to invalid IL or missing references)
			return default(Vector2);
		}

		public int GetNextLoopUVID(int uvChannel)
		{
			return 0;
		}

		public Vector2 GetNextLoopUV(int uvChannel)
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0008: Unknown result type (might be due to invalid IL or missing references)
			return default(Vector2);
		}

		public bool IsUVSharedLoop(ref EdLoopHelper targetLoop, int uvChannel)
		{
			return false;
		}

		public Vector3 GetDirection()
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0008: Unknown result type (might be due to invalid IL or missing references)
			return default(Vector3);
		}

		public bool IsLoopNextStrait()
		{
			return false;
		}

		public bool IsLoopNextStraitUV(int uvChannel)
		{
			return false;
		}

		public void UpdatePosNormalUV()
		{
		}

		public override string ToString()
		{
			return null;
		}

		internal bool GetUnwrappedChannel(int uvChannel)
		{
			return false;
		}

		public Vector3 MiddlePos()
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0008: Unknown result type (might be due to invalid IL or missing references)
			return default(Vector3);
		}
	}
}
