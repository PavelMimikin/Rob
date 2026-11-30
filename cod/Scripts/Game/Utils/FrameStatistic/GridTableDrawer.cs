using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading.Tasks;
using TMPro;
using UnityEngine;

namespace Utils.FrameStatistic
{
	[Serializable]
	public class GridTableDrawer
	{
		private class MetricRowView
		{
			private readonly Dictionary<MetricAggregation, TextMeshProUGUI> _cells;

			public MetricRowView(Transform parent, string name, float width, Color color, int fontSize, TMP_FontAsset fontAsset, Material material)
			{
			}

			public void AddCell(MetricAggregation type, TextMeshProUGUI textComp)
			{
			}

			public void UpdateValues(MetricBase metric)
			{
			}
		}

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct _003CDrawTable_003Ed__20 : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncVoidMethodBuilder _003C_003Et__builder;

			public GridTableDrawer _003C_003E4__this;

			public List<MetricBase> metrics;

			private TaskAwaiter _003C_003Eu__1;

			private void MoveNext()
			{
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			[DebuggerHidden]
			private void SetStateMachine(IAsyncStateMachine stateMachine)
			{
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct _003CInitialize_003Ed__16 : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncVoidMethodBuilder _003C_003Et__builder;

			public GridTableDrawer _003C_003E4__this;

			public Transform container;

			private TaskAwaiter _003C_003Eu__1;

			private void MoveNext()
			{
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			[DebuggerHidden]
			private void SetStateMachine(IAsyncStateMachine stateMachine)
			{
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		[Header("Settings")]
		[SerializeField]
		private float _nameColWidth;

		[SerializeField]
		private float _dataColWidth;

		[SerializeField]
		private float _rowHeight;

		[SerializeField]
		private int _fontSize;

		[SerializeField]
		private int _headerFontSize;

		[SerializeField]
		private Color _headerColor;

		[SerializeField]
		private Color _valueColor;

		[SerializeField]
		private Color _rowBgColor;

		[Header("TMP Resources")]
		[SerializeField]
		private TMP_FontAsset _fontAsset;

		[SerializeField]
		private Material _fontMaterial;

		private Transform _container;

		private GameObject _headerRow;

		private readonly Dictionary<MetricBase, MetricRowView> _rows;

		private MetricAggregation _lastFrameAggregations;

		private TMP_FontAsset _currentFontAsset;

		private Material _currentMaterial;

		[AsyncStateMachine(typeof(_003CInitialize_003Ed__16))]
		public void Initialize(Transform container)
		{
		}

		private Task LoadResourcesAsync()
		{
			return null;
		}

		private void LoadFromDirectReferences()
		{
		}

		private void SetupLayout()
		{
		}

		[AsyncStateMachine(typeof(_003CDrawTable_003Ed__20))]
		public void DrawTable(List<MetricBase> metrics)
		{
		}

		private void RebuildStructure(List<MetricBase> metrics, MetricAggregation allFlags)
		{
		}

		private List<MetricAggregation> GetActiveColumns(MetricAggregation flags)
		{
			return null;
		}

		public static GameObject CreatePanel(string name, Transform parent, Color color)
		{
			return null;
		}

		public static GameObject CreateRow(string name, Transform parent, float height = 30f)
		{
			return null;
		}

		public static TextMeshProUGUI CreateText(string name, Transform parent, float width, Color color, FontStyles style = FontStyles.Normal, int fontSize = 12, TMP_FontAsset fontAsset = null, Material material = null)
		{
			return null;
		}
	}
}
