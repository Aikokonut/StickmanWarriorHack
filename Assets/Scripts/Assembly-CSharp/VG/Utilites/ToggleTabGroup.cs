using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

namespace VG.Utilites
{
	public class ToggleTabGroup : MonoBehaviour
	{
		[Serializable]
		[CompilerGenerated]
		private sealed class __c
		{
			public static readonly __c __9_ef16a332b11a;

			public static Action<Transform, bool> __9__14_0;

			static __c()
			{
				__c obj = new __c();
				__9_ef16a332b11a = obj;
			}

			internal void _ctor__b__14_0(Transform t, bool isOn)
			{
				t.gameObject.SetActive(isOn);
			}
		}

		[CompilerGenerated]
		private sealed class __c__DisplayClass3_0
		{
			public ToggleTabGroup __4__this;

			public Toggle[] toggles;
		}

		[CompilerGenerated]
		private sealed class __c__DisplayClass3_1
		{
			public int iTemp;

			public Toggle toggle;

			public __c__DisplayClass3_0 CS_8__locals1;

			internal void Awake__b__0(bool isOn)
			{
				__Rewind.Note("1 part(s) of this method were not recovered: Frame value used as data (%1119 Add)");
				long bits = 0L;
				long num = 0L;
				__c__DisplayClass3_0 obj = CS_8__locals1;
				ToggleTabGroup toggleTabGroup = obj.__4__this;
				int num2 = iTemp;
				int selectedIndex = toggleTabGroup.SelectedIndex;
				if (num2 == selectedIndex)
				{
					if (!isOn)
					{
						toggle.isOn = true;
					}
					return;
				}
				__c__DisplayClass3_0 obj2;
				if (isOn)
				{
					toggleTabGroup.SelectedIndex = num2;
					if (selectedIndex >= 0)
					{
						obj.toggles[selectedIndex].isOn = false;
						obj2 = CS_8__locals1;
					}
					else
					{
						obj2 = obj;
					}
				}
				else
				{
					obj2 = obj;
				}
				ToggleTabGroup toggleTabGroup2 = obj2.__4__this;
				Action<Transform, bool> onTabChanged = toggleTabGroup2.OnTabChanged;
				_ = toggleTabGroup2._listTabs[iTemp];
				num = (num & -1095216660481L) | (long)(((isOn ? 1uL : 0uL) & 0xFFuL) << 32);
				onTabChanged(__Rewind.Reference<Transform>(bits), __Rewind.Opaque<byte>("__frame()") != 0);
			}
		}

		[SerializeField]
		private Transform _toggles;

		[SerializeField]
		private Transform _tabs;

		[SerializeField]
		private int _startIndex;

		private readonly List<Transform> _listTabs = new List<Transform>();

		public int SelectedIndex { get; private set; } = -1;

		public Action<Transform, bool> OnTabChanged { get; set; } = __c.__9__14_0 ?? (__c.__9__14_0 = __c.__9_ef16a332b11a._ctor__b__14_0);

		private void Awake()
		{
			//IL_00bc: Expected I4, but got I8
			//IL_00e9: Expected I4, but got I8
			__c__DisplayClass3_0 obj = new __c__DisplayClass3_0();
			obj.__4__this = this;
			obj.toggles = _toggles.GetComponentsInChildren<Toggle>(includeInactive: true);
			if (obj.toggles.Length == 0)
			{
				return;
			}
			int childCount = _tabs.childCount;
			Toggle[] array = obj.toggles;
			if (array.Length > childCount)
			{
				Debug.LogError("ToggleTabGroup: tabs count less than toggles count");
				return;
			}
			Toggle[] array2 = array;
			long num = 0L;
			while (array2.Length > num)
			{
				__c__DisplayClass3_1 obj2 = new __c__DisplayClass3_1();
				obj2.CS_8__locals1 = obj;
				obj2.toggle = obj2.CS_8__locals1.toggles[num];
				obj2.toggle.isOn = false;
				Transform child = _tabs.GetChild((int)num);
				child.gameObject.SetActive(value: false);
				_listTabs.Add(child);
				Toggle toggle = obj2.toggle;
				obj2.iTemp = (int)num;
				Toggle.ToggleEvent onValueChanged = toggle.onValueChanged;
				UnityAction<bool> call = obj2.Awake__b__0;
				onValueChanged.AddListener(call);
				array2 = obj.toggles;
				num++;
			}
			array2[_startIndex].isOn = true;
		}

		private void OnValidate()
		{
			int startIndex = _startIndex;
			int num = _toggles.GetComponentsInChildren<Toggle>(includeInactive: true).Length + -1;
			_startIndex = ((startIndex >= 0) ? ((startIndex >= num) ? num : startIndex) : 0);
		}
	}
}
