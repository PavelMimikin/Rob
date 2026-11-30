using System;
using System.Collections.Generic;
using UnityEngine;

namespace Game.Battle.FaceAnimation
{
	[Serializable]
	public class FaceIdleAnimation
	{
		[Serializable]
		public struct ShapeWeight
		{
			public string BlendShapeName;

			[Range(0f, 1f)]
			public float Weight;

			public ShapeWeight(string blendShapeName, float weight)
			{
				BlendShapeName = null;
				Weight = 0f;
			}
		}

		[Serializable]
		public class Expression
		{
			public string Name;

			[Min(0f)]
			public float Chance;

			[Tooltip("Случайно зеркалить Left/Right шейпы.")]
			public bool CanMirror;

			[Tooltip("Увести взгляд в точку Gaze на время эмоции (x зеркалится вместе с эмоцией или случайно).")]
			public bool OverrideGaze;

			public Vector2 Gaze;

			[Tooltip("Насколько эмоция гасит базовое настроение (улыбка не должна смешиваться с недовольством).")]
			[Range(0f, 1f)]
			public float SuppressMood;

			public Vector2 AttackRange;

			public Vector2 HoldRange;

			public Vector2 ReleaseRange;

			public List<ShapeWeight> Shapes;

			[NonSerialized]
			public int[] Indexes;

			[NonSerialized]
			public int[] MirroredIndexes;

			[NonSerialized]
			public float[] Delays;
		}

		[Serializable]
		public class NoiseChannel
		{
			public List<string> BlendShapes;

			[Range(0f, 1f)]
			public float Amplitude;

			[Min(0f)]
			public float Frequency;

			[NonSerialized]
			public int[] Indexes;
		}

		private enum GazeMode
		{
			Focus = 0,
			Scan = 1,
			Down = 2,
			Away = 3,
			Inspect = 4
		}

		[SerializeField]
		private bool _enabled;

		[Header("Mood")]
		[Tooltip("Базовое выражение лица, которое держится постоянно.")]
		[SerializeField]
		private List<ShapeWeight> _moodShapes;

		[Tooltip("Насколько медленно «плавает» сила настроения.")]
		[SerializeField]
		[Range(0f, 1f)]
		private float _moodVariation;

		[SerializeField]
		[Min(0f)]
		private float _moodFrequency;

		[Header("Gaze")]
		[SerializeField]
		private bool _gazeEnabled;

		[Tooltip("Множитель всех амплитуд взгляда.")]
		[SerializeField]
		[Range(0f, 2f)]
		private float _gazeScale;

		[Tooltip("Веса выбора следующего режима после фокуса.")]
		[SerializeField]
		[Min(0f)]
		private float _gazeFocusChance;

		[SerializeField]
		[Min(0f)]
		private float _gazeScanChance;

		[SerializeField]
		[Min(0f)]
		private float _gazeDownChance;

		[SerializeField]
		[Min(0f)]
		private float _gazeAwayChance;

		[SerializeField]
		[Min(0f)]
		private float _gazeInspectChance;

		[Tooltip("Разброс точки фокуса около центра.")]
		[SerializeField]
		[Range(0f, 1f)]
		private float _gazeFocusRadius;

		[SerializeField]
		private Vector2 _gazeFocusHoldRange;

		[Tooltip("Сколько точек проходит взгляд, когда осматривается.")]
		[SerializeField]
		private Vector2Int _gazeScanFixationsRange;

		[SerializeField]
		private Vector2 _gazeScanHoldRange;

		[Tooltip("Шаг взгляда по горизонтали между точками осмотра.")]
		[SerializeField]
		private Vector2 _gazeScanStepRange;

		[Tooltip("Шанс сменить направление осмотра на каждом шаге.")]
		[SerializeField]
		[Range(0f, 1f)]
		private float _gazeScanReverseChance;

		[SerializeField]
		private Vector2 _gazeScanVerticalRange;

		[Tooltip("Насколько взгляд поднимается, когда уходит далеко в сторону.")]
		[SerializeField]
		[Range(0f, 1f)]
		private float _gazeSideLift;

		[SerializeField]
		private Vector2 _gazeDownVerticalRange;

		[SerializeField]
		private Vector2 _gazeDownHoldRange;

		[SerializeField]
		private Vector2 _gazeAwayHorizontalRange;

		[SerializeField]
		private Vector2 _gazeAwayVerticalRange;

		[SerializeField]
		private Vector2 _gazeAwayHoldRange;

		[Tooltip("Разглядывает точку в стороне: водит взглядом вокруг неё мелкими шагами.")]
		[SerializeField]
		private Vector2 _gazeInspectHorizontalRange;

		[SerializeField]
		private Vector2 _gazeInspectVerticalRange;

		[SerializeField]
		[Range(0f, 0.5f)]
		private float _gazeInspectRadius;

		[SerializeField]
		private Vector2Int _gazeInspectFixationsRange;

		[SerializeField]
		private Vector2 _gazeInspectHoldRange;

		[Tooltip("Насколько раскрываются глаза, когда смотрит далеко в сторону.")]
		[SerializeField]
		[Range(0f, 1f)]
		private float _gazeSideWiden;

		[Tooltip("Микросаккады — мелкие подёргивания взгляда во время фиксации.")]
		[SerializeField]
		[Range(0f, 0.2f)]
		private float _gazeMicroRadius;

		[SerializeField]
		private Vector2 _gazeMicroIntervalRange;

		[Tooltip("Длительность саккады: база + множитель * расстояние.")]
		[SerializeField]
		private Vector2 _gazeSaccadeDuration;

		[Tooltip("Насколько веки опускаются, когда смотрит вниз.")]
		[SerializeField]
		[Range(0f, 1f)]
		private float _gazeLidFollow;

		[Tooltip("Насколько поднимаются брови и веки, когда смотрит вверх.")]
		[SerializeField]
		[Range(0f, 1f)]
		private float _gazeBrowFollow;

		[Tooltip("Сдвиг взгляда, начиная с которого может сработать моргание.")]
		[SerializeField]
		[Range(0f, 1f)]
		private float _blinkOnGazeShiftThreshold;

		[SerializeField]
		[Range(0f, 1f)]
		private float _blinkOnGazeShiftChance;

		[Header("Expressions")]
		[SerializeField]
		private Vector2 _expressionPauseRange;

		[SerializeField]
		private Vector2 _expressionIntensityRange;

		[Tooltip("Разброс старта отдельных шейпов, сек — чтобы части лица двигались не синхронно.")]
		[SerializeField]
		[Min(0f)]
		private float _expressionStagger;

		[Tooltip("Лёгкое «дыхание» силы эмоции во время удержания.")]
		[SerializeField]
		[Range(0f, 0.5f)]
		private float _expressionWobble;

		[SerializeField]
		private List<Expression> _expressions;

		[Header("Noise")]
		[SerializeField]
		private List<NoiseChannel> _noiseChannels;

		private int _eyeLookInLeft;

		private int _eyeLookOutLeft;

		private int _eyeLookUpLeft;

		private int _eyeLookDownLeft;

		private int _eyeLookInRight;

		private int _eyeLookOutRight;

		private int _eyeLookUpRight;

		private int _eyeLookDownRight;

		private int _eyeBlinkLeft;

		private int _eyeBlinkRight;

		private int _eyeWideLeft;

		private int _eyeWideRight;

		private int _browInnerUp;

		private int[] _moodIndexes;

		private bool _isStarted;

		private float _time;

		private float _noiseSeed;

		private GazeMode _gazeMode;

		private int _gazeFixationsLeft;

		private float _gazeScanDirection;

		private Vector2 _gazeInspectAnchor;

		private Vector2 _gazeFixation;

		private Vector2 _gazeFrom;

		private Vector2 _gazeTo;

		private Vector2 _gazeCurrent;

		private float _gazeHoldTime;

		private float _gazeMicroTime;

		private float _gazeSaccadeTime;

		private float _gazeSaccadeLength;

		private bool _blinkRequested;

		private bool _isExpressionActive;

		private float _expressionTime;

		private float _expressionPause;

		private float _expressionAttack;

		private float _expressionHold;

		private float _expressionRelease;

		private float _expressionIntensity;

		private int _expression;

		private bool _isExpressionMirrored;

		public void Resolve(Dictionary<string, int> blendShapeNameToIndexes)
		{
		}

		public bool Evaluate(float deltaTime, float[] weights)
		{
			return false;
		}

		private void Start()
		{
		}

		private void EvaluateMood(float[] weights, float scale)
		{
		}

		private void EvaluateNoise(float[] weights)
		{
		}

		private float Noise(float offset, float frequency)
		{
			return 0f;
		}

		private float EvaluateExpression(float deltaTime, float[] weights)
		{
			return 0f;
		}

		private float ExpressionEnvelope(float time)
		{
			return 0f;
		}

		private void StartExpression()
		{
		}

		private int PickExpression()
		{
			return 0;
		}

		private void EvaluateGaze(float deltaTime, float[] weights)
		{
		}

		private void NextGazeFixation()
		{
		}

		private Vector2 NextScanPoint()
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0008: Unknown result type (might be due to invalid IL or missing references)
			return default(Vector2);
		}

		private Vector2 NextInspectPoint()
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0008: Unknown result type (might be due to invalid IL or missing references)
			return default(Vector2);
		}

		private void SetFixation(GazeMode mode, Vector2 point, float hold)
		{
		}

		private void LookAt(Vector2 point)
		{
		}

		private Vector2 RandomFocusPoint()
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0008: Unknown result type (might be due to invalid IL or missing references)
			return default(Vector2);
		}

		private static void Add(float[] weights, int index, float value)
		{
		}

		private static int IndexOf(Dictionary<string, int> blendShapeNameToIndexes, string name)
		{
			return 0;
		}

		private static float RandomRange(Vector2 range)
		{
			return 0f;
		}

		private static float RandomSign()
		{
			return 0f;
		}

		private static float SmootherStep(float t)
		{
			return 0f;
		}

		private static string Mirror(string name)
		{
			return null;
		}

		private static List<ShapeWeight> CreateDefaultMood()
		{
			return null;
		}

		private static List<Expression> CreateDefaultExpressions()
		{
			return null;
		}

		private static List<NoiseChannel> CreateDefaultNoiseChannels()
		{
			return null;
		}
	}
}
