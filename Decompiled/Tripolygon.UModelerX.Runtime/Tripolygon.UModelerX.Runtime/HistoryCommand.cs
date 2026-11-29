using System;
using UnityEngine;

namespace Tripolygon.UModelerX.Runtime;

[Serializable]
public class HistoryCommand
{
	public int layerid;

	public string channel;

	public virtual int DrawHistoryCount => 0;

	public virtual bool ResetDrawHistoryCount => false;

	public virtual void Execute(TexturePaintData data)
	{
	}

	public virtual void ExecuteForPreview(TexturePaintData data, RenderTexture target)
	{
	}
}
