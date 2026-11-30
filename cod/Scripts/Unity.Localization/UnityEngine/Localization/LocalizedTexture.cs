using System;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using UnityEngine.UIElements;

namespace UnityEngine.Localization
{
	[Serializable]
	[UxmlObject]
	public class LocalizedTexture : LocalizedAsset<Texture>
	{
		[Serializable]
		public new class UxmlSerializedData : LocalizedAsset<Texture>.UxmlSerializedData
		{
			[RegisterUxmlCache]
			[Conditional("UNITY_EDITOR")]
			public new static void Register()
			{
			}

			public override object CreateInstance()
			{
				return null;
			}
		}

		protected override BindingResult ApplyDataBindingValue([In][IsReadOnly] ref BindingContext context, Texture value)
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0008: Unknown result type (might be due to invalid IL or missing references)
			return default(BindingResult);
		}
	}
}
