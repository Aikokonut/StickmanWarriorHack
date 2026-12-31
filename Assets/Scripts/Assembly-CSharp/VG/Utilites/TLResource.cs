using System;
using System.Collections.Generic;
using System.Linq;
using DG.Tweening;
using UnityEngine;

namespace VG.Utilites
{
	public class TLResource : ScriptableObject
	{
		[HideInInspector]
		[SerializeField]
		private TLElement[] _elements = new TLElement[0];

		public float TweensTimeScale
		{
			get
			{
				return DOTween.timeScale;
			}
			set
			{
				DOTween.timeScale = value;
			}
		}

		public void AddElement(TLElement element)
		{
			List<TLElement> list = _elements.ToList();
			list.Add(element);
			_elements = list.ToArray();
		}

		public void RemoveElement(string elementName)
		{
			List<TLElement> list = _elements.ToList();
			list.Remove(GetElement(elementName));
			_elements = list.ToArray();
		}

		public TLElement GetElement(string elementName)
		{
			TLElement[] elements = _elements;
			for (int i = 0; i < elements.Length; i++)
			{
				if (elements[i] != null && elements[i].Name == elementName)
				{
					return elements[i];
				}
			}
			return null;
		}

		public TLElement[] GetElements()
		{
			return _elements;
		}

		public void MoveElementUp(TLElement element)
		{
			List<TLElement> list = _elements.ToList();
			int num = list.IndexOf(element);
			int index = num + -1;
			if (num >= 1)
			{
				list.RemoveAt(num);
				list.Insert(index, element);
				_elements = list.ToArray();
			}
		}

		public void MoveElementDown(TLElement element)
		{
			List<TLElement> list = _elements.ToList();
			int num = list.IndexOf(element);
			if (num >= 0 && list.Count + -1 > num)
			{
				list.RemoveAt(num);
				list.Insert(num + 1, element);
				_elements = list.ToArray();
			}
		}
	}
}
