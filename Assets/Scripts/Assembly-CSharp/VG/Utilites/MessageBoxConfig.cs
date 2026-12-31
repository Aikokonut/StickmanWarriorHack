using System;
using UnityEngine;

namespace VG.Utilites
{
	public class MessageBoxConfig
	{
		public string Header { get; private set; }

		public string Text { get; private set; }

		public Sprite Image { get; private set; }

		public string OkName { get; private set; }

		public bool HasCancel { get; private set; }

		public string CancelName { get; private set; }

		public Action OnOkAction { get; private set; }

		public Action<string> OnOkInputAction { get; private set; }

		public Action OnCancelAction { get; private set; }

		public Action<string> OnCancelInputAction { get; private set; }

		public Action OnHideAction { get; private set; }

		public Action<string> OnHideInputAction { get; private set; }

		public bool HasAdditional { get; private set; }

		public string AdditionalName { get; private set; }

		public Action OnAdditionalAction { get; private set; }

		public Action<string> OnAdditionalInputAction { get; private set; }

		public bool HasInput { get; private set; }

		public string DefaultInputText { get; private set; }

		public MessageBoxConfig SetHeader(string header)
		{
			Header = header;
			return this;
		}

		public MessageBoxConfig SetText(string text)
		{
			Text = text;
			return this;
		}

		public MessageBoxConfig SetImage(Sprite image)
		{
			Image = image;
			return this;
		}

		public MessageBoxConfig SetOk(string name, Action action = null)
		{
			OkName = name;
			OnOkAction = action;
			return this;
		}

		public MessageBoxConfig SetOk(string name, Action<string> inputAction)
		{
			OkName = name;
			OnOkInputAction = inputAction;
			return this;
		}

		public MessageBoxConfig SetOk(Action action)
		{
			OnOkAction = action;
			return this;
		}

		public MessageBoxConfig SetOk(Action<string> inputAction)
		{
			OnOkInputAction = inputAction;
			return this;
		}

		public MessageBoxConfig SetCancel(string name, Action action = null)
		{
			HasCancel = true;
			CancelName = name;
			OnCancelAction = action;
			return this;
		}

		public MessageBoxConfig SetCancel(string name, Action<string> inputAction)
		{
			HasCancel = true;
			CancelName = name;
			OnCancelInputAction = inputAction;
			return this;
		}

		public MessageBoxConfig SetCancel(Action action = null)
		{
			HasCancel = true;
			OnCancelAction = action;
			return this;
		}

		public MessageBoxConfig SetCancel(Action<string> inputAction)
		{
			HasCancel = true;
			OnCancelInputAction = inputAction;
			return this;
		}

		public MessageBoxConfig SetAdditional(string name, Action action = null)
		{
			HasAdditional = true;
			AdditionalName = name;
			OnAdditionalAction = action;
			return this;
		}

		public MessageBoxConfig SetAdditional(string name, Action<string> inputAction)
		{
			HasAdditional = true;
			AdditionalName = name;
			OnAdditionalInputAction = inputAction;
			return this;
		}

		public MessageBoxConfig SetInput(string defaultInputText = null)
		{
			HasInput = true;
			DefaultInputText = defaultInputText;
			return this;
		}

		public MessageBoxConfig SetOnHide(Action action)
		{
			OnHideAction = action;
			return this;
		}

		public MessageBoxConfig SetOnHide(Action<string> inputAction)
		{
			OnHideInputAction = inputAction;
			return this;
		}
	}
}
