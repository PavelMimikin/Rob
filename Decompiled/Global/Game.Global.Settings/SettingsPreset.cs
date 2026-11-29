using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Core;
using Game.Global.Chat;
using Game.Global.Settings.BattleAssistance;
using Game.Global.Settings.PerformanceInfo;
using Game.Global.Settings.Tutorial;
using Game.Global.Settings.VoiceChat;
using Game.Global.Social;
using UnityEngine;

namespace Game.Global.Settings;

[CreateAssetMenu(fileName = "SettingsPreset", menuName = "ScriptableObjects/Settings/SettingsPreset", order = 0)]
public class SettingsPreset : ScriptableObject
{
	private static readonly Dictionary<SettingsQualityDescription, Func<SettingsPreset, GraphicsSettingsPreset>> _presetsByQuality;

	[field: Header("Game")]
	[field: SerializeField]
	public GameSettingsPreset GameSettings { get; private set; }

	[field: SerializeField]
	public TutorialSettingsPreset TutorialSettings { get; private set; }

	[field: SerializeField]
	public BattleAssistanceSettingsPreset BattleAssistanceSettings { get; private set; }

	[field: SerializeField]
	public PerformanceInfoSettingsPreset PerformanceInfoSettings { get; private set; }

	[field: Header("Chat")]
	[field: SerializeField]
	public ChatSettingsPreset ChatSettings { get; private set; }

	[field: SerializeField]
	public VoiceChatSettingsPreset VoiceChatSettings { get; private set; }

	[field: Header("Social")]
	[field: SerializeField]
	public SocialSettingsPreset SocialSettings { get; private set; }

	[field: Header("Graphics")]
	[field: SerializeField]
	public IdentifiedProperty<SettingsQualityDescription> DefaultSettingQuality { get; private set; }

	[field: SerializeField]
	private GraphicsSettingsPreset Minimum { get; set; }

	[field: SerializeField]
	private GraphicsSettingsPreset Low { get; set; }

	[field: SerializeField]
	private GraphicsSettingsPreset Middle { get; set; }

	[field: SerializeField]
	private GraphicsSettingsPreset High { get; set; }

	[field: SerializeField]
	private GraphicsSettingsPreset Ultra { get; set; }

	[field: Header("Limits")]
	[field: SerializeField]
	public Vector2 GraphicsScaleRange
	{
		[CompilerGenerated]
		get
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			return field;
		}
		[CompilerGenerated]
		private set
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			field = value;
		}
	}

	[field: SerializeField]
	public Vector2 VolumeRange
	{
		[CompilerGenerated]
		get
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			return field;
		}
		[CompilerGenerated]
		private set
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			field = value;
		}
	}

	[field: SerializeField]
	public Vector2 SensitivityRange
	{
		[CompilerGenerated]
		get
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			return field;
		}
		[CompilerGenerated]
		private set
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			field = value;
		}
	}

	public GraphicsSettingsPreset GetGraphicsSettingsPreset(SettingsQualityDescription graphicsSettingQuality)
	{
		return null;
	}
}
