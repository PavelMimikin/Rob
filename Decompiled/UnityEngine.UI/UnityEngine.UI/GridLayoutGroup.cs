namespace UnityEngine.UI;

[AddComponentMenu("Layout/Grid Layout Group", 152)]
public class GridLayoutGroup : LayoutGroup
{
	public enum Corner
	{
		UpperLeft,
		UpperRight,
		LowerLeft,
		LowerRight
	}

	public enum Axis
	{
		Horizontal,
		Vertical
	}

	public enum Constraint
	{
		Flexible,
		FixedColumnCount,
		FixedRowCount
	}

	[SerializeField]
	protected Corner m_StartCorner;

	[SerializeField]
	protected Axis m_StartAxis;

	[SerializeField]
	protected Vector2 m_CellSize;

	[SerializeField]
	protected Vector2 m_Spacing;

	[SerializeField]
	protected Constraint m_Constraint;

	[SerializeField]
	protected int m_ConstraintCount;

	public Corner startCorner
	{
		get
		{
			return Corner.UpperLeft;
		}
		set
		{
		}
	}

	public Axis startAxis
	{
		get
		{
			return Axis.Horizontal;
		}
		set
		{
		}
	}

	public Vector2 cellSize
	{
		get
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0008: Unknown result type (might be due to invalid IL or missing references)
			return default;
		}
		set
		{
		}
	}

	public Vector2 spacing
	{
		get
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0008: Unknown result type (might be due to invalid IL or missing references)
			return default;
		}
		set
		{
		}
	}

	public Constraint constraint
	{
		get
		{
			return Constraint.Flexible;
		}
		set
		{
		}
	}

	public int constraintCount
	{
		get
		{
			return 0;
		}
		set
		{
		}
	}

	protected GridLayoutGroup()
	{
	}

	public override void CalculateLayoutInputHorizontal()
	{
	}

	public override void CalculateLayoutInputVertical()
	{
	}

	public override void SetLayoutHorizontal()
	{
	}

	public override void SetLayoutVertical()
	{
	}

	private void SetCellsAlongAxis(int axis)
	{
	}
}
