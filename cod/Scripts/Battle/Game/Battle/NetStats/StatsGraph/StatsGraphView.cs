using System.Collections.Generic;
using ColorTheme;
using Core;
using UnityEngine;
using UnityEngine.UI;

namespace Game.Battle.NetStats.StatsGraph
{
	public abstract class StatsGraphView<TData> : MonoBehaviour, ISerializationCallbackReceiver
	{
		[SerializeField]
		private Image _image;

		[SerializeField]
		protected PaletteColor _background;

		protected Color32 _backgroundColor;

		private Texture2D _texture;

		private Color32[] _emptyColumn;

		private int _width;

		private int _height;

		private int _size;

		private Color32[] _textureData;

		public void Init(int width, int height, IRegisterDisposable registerDisposable)
		{
		}

		public void DrawGraph(IReadOnlyCollection<TData> datas)
		{
		}

		protected abstract void FillColumn(TData data, Color32[] textureData, int width, int height, int x);

		protected virtual void PostProcessing(Texture2D texture2D, int width)
		{
		}

		public void OnBeforeSerialize()
		{
		}

		public virtual void OnAfterDeserialize()
		{
		}
	}
}
