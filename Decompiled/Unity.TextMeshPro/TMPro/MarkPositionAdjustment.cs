using System;
using UnityEngine;

namespace TMPro;

[Serializable]
public struct MarkPositionAdjustment
{
	[SerializeField]
	private float m_XPositionAdjustment = 0f;

	[SerializeField]
	private float m_YPositionAdjustment = 0f;

	public float xPositionAdjustment
	{
		get
		{
			return 0f;
		}
		set
		{
		}
	}

	public float yPositionAdjustment
	{
		get
		{
			return 0f;
		}
		set
		{
		}
	}

	public MarkPositionAdjustment(float x, float y)
	{
	}
}
