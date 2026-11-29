using System;
using UnityEngine;

namespace Cinemachine;

[Serializable]
[DocumentationSorting(DocumentationSortingAttribute.Level.UserRef)]
public struct CinemachineBlendDefinition
{
	[DocumentationSorting(DocumentationSortingAttribute.Level.UserRef)]
	public enum Style
	{
		Cut,
		EaseInOut,
		EaseIn,
		EaseOut,
		HardIn,
		HardOut,
		Linear,
		Custom
	}

	[Tooltip("Shape of the blend curve")]
	public Style m_Style = Style.Cut;

	[Tooltip("Duration of the blend, in seconds")]
	public float m_Time = 0f;

	public AnimationCurve m_CustomCurve = null;

	private static AnimationCurve[] sStandardCurves;

	public float BlendTime => 0f;

	public AnimationCurve BlendCurve => null;

	public CinemachineBlendDefinition(Style style, float time)
	{
	}

	private void CreateStandardCurves()
	{
	}
}
