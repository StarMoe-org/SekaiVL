using System;
using UnityEngine;
using UnityEngine.UI;

namespace MagicaCloth
{
	public class UIPartsItem : global::UnityEngine.MonoBehaviour
	{
		public global::UnityEngine.UI.Text text;

		public global::UnityEngine.UI.Button prefButton;

		public global::UnityEngine.UI.Button nextButton;

		private int id;

		private void Start()
		{
		}

		public void Init(string title, int id, global::System.Action<int, int> onClick)
		{
			text.text = title;
			global::UnityEngine.UI.Button button = prefButton;
			this.id = id;
			button.onClick.AddListener(() =>
			{
				UIPartsItem uIPartsItem = this;
				onClick(uIPartsItem.id, -1);
			});
			nextButton.onClick.AddListener(() =>
			{
				UIPartsItem uIPartsItem = this;
				onClick(uIPartsItem.id, 1);
			});
		}
	}
}
