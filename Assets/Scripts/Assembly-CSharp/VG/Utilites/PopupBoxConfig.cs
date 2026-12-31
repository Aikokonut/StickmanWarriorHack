using System;
using UnityEngine;

namespace VG.Utilites
{
	public class PopupBoxConfig
	{
		public string Text { get; private set; }

		public Sprite Image { get; private set; }

		public Action OnOkAction { get; private set; }

		public Action OnCancelAction { get; private set; }

		public Action OnHideAction { get; private set; }

		public PopupBoxConfig SetText(string text)
		{
			Text = text;
			return this;
		}

		public PopupBoxConfig SetImage(Sprite image)
		{
			Image = image;
			return this;
		}

		public PopupBoxConfig SetOk(Action action)
		{
			OnOkAction = action;
			return this;
		}

		public PopupBoxConfig SetCancel(Action action = null)
		{
			OnCancelAction = action;
			return this;
		}

		public PopupBoxConfig SetOnHide(Action action)
		{
			OnHideAction = action;
			return this;
		}
	}
}
