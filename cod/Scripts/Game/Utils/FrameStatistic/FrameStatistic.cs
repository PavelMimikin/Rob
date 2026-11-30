using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

namespace Utils.FrameStatistic
{
	public class FrameStatistic : MonoBehaviour
	{
		[Header("Global Settings")]
		[SerializeField]
		private float _uiRefreshRate;

		[SerializeReference]
		private List<MetricBase> _metrics;

		[Header("Table Drawer Settings")]
		[SerializeField]
		private GridTableDrawer _drawer;

		[Header("Log Drawer Settings")]
		[SerializeField]
		private LogTableDrawer _logDrawer;

		private float _uiTimer;

		private RectTransform _tableContainer;

		private Key _logMetricsKey;

		private Key _saveLogsKey;

		private void Start()
		{
		}

		public void Toggle()
		{
		}

		private void OnDestroy()
		{
		}

		private void Update()
		{
		}

		[ContextMenu("Log Current Metrics")]
		public void LogCurrentMetrics()
		{
		}

		[ContextMenu("Save logs in File")]
		public void SafeMetricsLogsToFile()
		{
		}

		[ContextMenu("Open log Folder")]
		public void OpenLogFolder()
		{
		}

		[ContextMenu("Delete Log File")]
		public void DeleteLogFile()
		{
		}

		private void HandleHotkeys()
		{
		}

		[ContextMenu("Add: Total Frame Time")]
		private void AddTotal()
		{
		}

		[ContextMenu("Add: CPU Main Thread")]
		private void AddMain()
		{
		}

		[ContextMenu("Add: CPU Render Thread")]
		private void AddRender()
		{
		}

		[ContextMenu("Add: GPU Time")]
		private void AddGpu()
		{
		}

		[ContextMenu("Add: GC Bytes")]
		private void AddGc()
		{
		}

		[ContextMenu("Add: GC Count")]
		private void AddGcCount()
		{
		}

		[ContextMenu("Add FPS Metric")]
		private void AddFPS()
		{
		}
	}
}
