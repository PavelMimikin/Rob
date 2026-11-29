using System.Runtime.CompilerServices;

namespace UnityEngine.EventSystems;

public class AxisEventData : BaseEventData
{
	public Vector2 moveVector
	{
		[CompilerGenerated]
		get
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			return field;
		}
		[CompilerGenerated]
		set
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			field = value;
		}
	}

	public MoveDirection moveDir { get; set; }

	public AxisEventData(EventSystem eventSystem)
		: base(null)
	{
	}
}
