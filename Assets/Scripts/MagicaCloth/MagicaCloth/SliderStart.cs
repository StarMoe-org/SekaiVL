using UnityEngine;
using UnityEngine.UI;

namespace MagicaCloth
{
	public class SliderStart : global::UnityEngine.MonoBehaviour
	{
		[global::UnityEngine.SerializeField]
		private global::UnityEngine.UI.Text text;

		[global::UnityEngine.SerializeField]
		private string lable = "";

		[global::UnityEngine.SerializeField]
		private string format = "0.00";

		private string formatString;

		private void Start()
		{
			formatString = "{0} ({1:" + format + "})";
			global::UnityEngine.UI.Slider component = GetComponent<global::UnityEngine.UI.Slider>();
			if ((bool)component)
			{
				component.onValueChanged.AddListener(OnChangeValue);
				float value = component.value;
				component.value = 0.001f;
				component.value = value;
			}
		}

		private void OnChangeValue(float value)
		{
			if ((bool)this.text)
			{
				string text = formatString;
				this.text.text = string.Format(text, lable, value);
			}
		}
	}
}
