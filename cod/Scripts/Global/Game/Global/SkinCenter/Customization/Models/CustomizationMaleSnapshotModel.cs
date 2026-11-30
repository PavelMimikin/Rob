using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using Content.ContentWrappers;
using Game.Global.SkinCenter.ViewDescriptions.Character;
using Models.Models.CustomizationModel;
using Models.References.Character.Customizer;
using Models.References.Cop;
using Models.References.Tattoo;

namespace Game.Global.SkinCenter.Customization.Models
{
	public class CustomizationMaleSnapshotModel : ICustomizationSnapshotModel
	{
		[CompilerGenerated]
		private sealed class _003CGetContentToLoad_003Ed__91 : IEnumerable<ILoadedContent>, IEnumerable, IEnumerator<ILoadedContent>, IEnumerator, IDisposable
		{
			private int _003C_003E1__state;

			private ILoadedContent _003C_003E2__current;

			private int _003C_003El__initialThreadId;

			public CustomizationMaleSnapshotModel _003C_003E4__this;

			private IEnumerator<ILoadedContent> _003C_003E7__wrap1;

			ILoadedContent IEnumerator<ILoadedContent>.Current
			{
				[DebuggerHidden]
				get
				{
					return null;
				}
			}

			object IEnumerator.Current
			{
				[DebuggerHidden]
				get
				{
					return null;
				}
			}

			[DebuggerHidden]
			public _003CGetContentToLoad_003Ed__91(int _003C_003E1__state)
			{
			}

			[DebuggerHidden]
			void IDisposable.Dispose()
			{
			}

			private bool MoveNext()
			{
				return false;
			}

			bool IEnumerator.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				return this.MoveNext();
			}

			private void _003C_003Em__Finally1()
			{
			}

			private void _003C_003Em__Finally2()
			{
			}

			private void _003C_003Em__Finally3()
			{
			}

			private void _003C_003Em__Finally4()
			{
			}

			private void _003C_003Em__Finally5()
			{
			}

			private void _003C_003Em__Finally6()
			{
			}

			private void _003C_003Em__Finally7()
			{
			}

			private void _003C_003Em__Finally8()
			{
			}

			private void _003C_003Em__Finally9()
			{
			}

			private void _003C_003Em__Finally10()
			{
			}

			private void _003C_003Em__Finally11()
			{
			}

			private void _003C_003Em__Finally12()
			{
			}

			[DebuggerHidden]
			void IEnumerator.Reset()
			{
			}

			[DebuggerHidden]
			IEnumerator<ILoadedContent> IEnumerable<ILoadedContent>.GetEnumerator()
			{
				return null;
			}

			[DebuggerHidden]
			IEnumerator IEnumerable.GetEnumerator()
			{
				return null;
			}
		}

		private readonly CustomizerViewDescription _customizerViewDescription;

		private int _version;

		private CharacterBeardDescription _beard;

		private CharacterBodyDescription _body;

		private CharacterHairDescription _hair;

		private CharacterHeadDescription _head;

		private CharacterHairColorDescription _hairColor;

		private CharacterHairColorDescription _eyebrowsColor;

		private CharacterHairColorDescription _hairExtraColor;

		private CharacterHairColorDescription _beardColor;

		private CharacterHairColorDescription _beardExtraColor;

		private CharacterSkinColorDescription _skinColor;

		private CharacterBagDescription _bag;

		private CharacterMaskDescription _mask;

		private CharacterEyeColorDescription _eyeColor;

		private CharacterMarkDescription _mark;

		private CharacterKeychainDescription _keychain;

		private TattooDescription _tattoo;

		private bool _isCopEquipVisible;

		private bool _isPrisonerEquipVisible;

		private bool _isNaked;

		private CopCustomizeDescription _copCustomizeDescription;

		public bool IsBagVisible { get; private set; }

		public bool IsBagStrapVisible { get; private set; }

		public bool IsMaskVisible { get; private set; }

		public bool IsDetailCustomization { get; private set; }

		public bool IsTattooAnimationVisible { get; private set; }

		public bool ForceBald { get; private set; }

		public int TattooGrade { get; private set; }

		public MaskType MaskType
		{
			get
			{
				return MaskType.Type01NoMask;
			}
		}

		public CharacterBagViewDescription Bag
		{
			get
			{
				return null;
			}
		}

		public CharacterBeardViewDescription Beard
		{
			get
			{
				return null;
			}
		}

		public CharacterBodyViewDescription Body
		{
			get
			{
				return null;
			}
		}

		public CharacterHairViewDescription Hair
		{
			get
			{
				return null;
			}
		}

		public CharacterHeadViewDescription Head
		{
			get
			{
				return null;
			}
		}

		public CharacterMarkViewDescription Mark
		{
			get
			{
				return null;
			}
		}

		public CharacterMaskViewDescription Mask
		{
			get
			{
				return null;
			}
		}

		public CharacterFMakeupViewDescription Makeup
		{
			get
			{
				return null;
			}
		}

		public CharacterKeychainViewDescription Keychain
		{
			get
			{
				return null;
			}
		}

		public CharacterTattooSetViewDescription Tattoo
		{
			get
			{
				return null;
			}
		}

		public CharacterKeychainsViewDescription KeychainsViewDescription
		{
			get
			{
				return null;
			}
		}

		public CharacterHairColorViewDescription HairColor
		{
			get
			{
				return null;
			}
		}

		public CharacterHairColorViewDescription EyebrowsColor
		{
			get
			{
				return null;
			}
		}

		public CharacterHairColorViewDescription HairExtraColor
		{
			get
			{
				return null;
			}
		}

		public CharacterHairColorViewDescription BeardColor
		{
			get
			{
				return null;
			}
		}

		public CharacterHairColorViewDescription BeardExtraColor
		{
			get
			{
				return null;
			}
		}

		public CharacterSkinColorViewDescription SkinColor
		{
			get
			{
				return null;
			}
		}

		public CharacterEyesColorViewDescription EyesColor
		{
			get
			{
				return null;
			}
		}

		public CustomizationMaleSnapshotModel(CustomizerViewDescription customizerViewDescription)
		{
		}

		public void Set(ICustomizationModel customizationModel, int version, CharacterCustomizationModel characterCustomizationModel)
		{
		}

		public bool IsEquals(int version, CharacterCustomizationModel characterCustomizationModel)
		{
			return false;
		}

		[IteratorStateMachine(typeof(_003CGetContentToLoad_003Ed__91))]
		public IEnumerable<ILoadedContent> GetContentToLoad()
		{
			return null;
		}
	}
}
