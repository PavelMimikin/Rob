using System;
using System.Collections.Generic;
using UnityEngine;

namespace Tripolygon.UModelerX.Runtime
{
	[Serializable]
	public class CommandDuplicateLayer : HistoryCommand
	{
		[Serializable]
		public class BackupLayer
		{
			public int layerid;

			public int groupId;

			public int insertIndex;

			public string name;

			public TexturePaintLayer.Type type;

			public BlendType blendtype;

			public int opacity;

			public List<TexturePaintPropertyBackup> properties;

			public Vector2 tiling;

			public Vector2 offset;

			public Vector3 decalnormal;

			public Vector3 decalsize;

			public float decalrotation;

			public Vector2 decalposition;

			public Vector3 cameraposition;

			public Vector3 cameradirection;

			public bool iso;

			public string textContent;

			public string textFontIdentifier;

			public int textFontSize;

			public bool textBold;

			public bool textItalic;

			public TextAnchor textAlignment;

			public Color textColor;

			public Vector4 textBoxRect;

			public TexturePaintLayer.ParametricShapeKind shapeKind;

			public Vector2 shapeAnchor;

			public Vector2 shapeCurrent;

			public float shapeStrokeWidth;

			public Color shapeStrokeColor;

			public Color shapeFillColor;

			public int shapeStrokeStyle;

			public float shapeCornerRadius;

			public int shapeLineCap;

			public string parametricChannel;

			public Matrix4x4 parametricContentToWorld;

			public Vector2[] parametricQuadCorners;
		}

		[Serializable]
		public class TexturePaintPropertyBackup
		{
			public string channel;

			public Color color;

			public float value;

			public Texture filltexture;
		}

		[SerializeField]
		private BackupLayer backupLayer;

		public CommandDuplicateLayer()
		{
		}

		public CommandDuplicateLayer(int newLayerId, int originalLayerId, int groupId, TexturePaintData texturePaintData)
		{
		}

		public override void Execute(TexturePaintData texturePaintData)
		{
		}

		private BackupLayer BackupLayerData(TexturePaintLayer layer, int groupId, TexturePaintData texturePaintData)
		{
			return null;
		}

		private void CreateNewLayer(int newLayerId, BackupLayer backupLayer, TexturePaintData texturePaintData)
		{
		}
	}
}
