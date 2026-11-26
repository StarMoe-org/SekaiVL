using System;
using UnityEngine.UI;

namespace UnityEngine.Rendering.UI
{
	public class DebugUIHandlerValue : DebugUIHandlerWidget
	{
		public global::UnityEngine.UI.Text nameLabel;

		public global::UnityEngine.UI.Text valueLabel;

		private global::UnityEngine.Rendering.DebugUI.Value m_Field;

		protected internal float m_Timer;

		private static readonly global::UnityEngine.Color k_ZeroColor = new global::UnityEngine.Color
		{
			r = 0.5f,
			g = 0.5f,
			b = 0.5f,
			a = 1f
		};

		protected override void OnEnable()
		{
			m_Timer = 0f;
		}

		internal override void SetWidget(global::UnityEngine.Rendering.DebugUI.Widget widget)
		{
			m_Widget = widget;
			m_Field = CastWidget<global::UnityEngine.Rendering.DebugUI.Value>();
			global::UnityEngine.Rendering.DebugUI.Value field = m_Field;
			nameLabel.text = field.displayName;
		}

		public override bool OnSelection(bool fromNext, DebugUIHandlerWidget previous)
		{
			nameLabel.color = colorSelected;
			valueLabel.color = colorSelected;
			return true;
		}

		public override void OnDeselection()
		{
			nameLabel.color = colorDefault;
			valueLabel.color = colorDefault;
		}

		private void Update()
		{
			global::UnityEngine.Rendering.DebugUI.Value field = m_Field;
			float num = m_Timer;
			if (num >= field.refreshRate)
			{
				object value = field.GetValue();
				global::UnityEngine.Rendering.DebugUI.Value field2 = m_Field;
				valueLabel.text = field2.FormatString(value);
				if (value != null && value is float)
				{
					global::UnityEngine.UI.Text text = valueLabel;
					if ((float)value == 0f)
					{
						if (text is null)
						{
							throw new global::System.NullReferenceException();
						}
						text.color = k_ZeroColor;
					}
					else
					{
						text.color = colorDefault;
					}
				}
				global::UnityEngine.Rendering.DebugUI.Value field3 = m_Field;
				float timer = m_Timer;
				float refreshRate = field3.refreshRate;
				m_Timer = timer - refreshRate;
				num = timer - refreshRate;
			}
			m_Timer = num + global::UnityEngine.Time.deltaTime;
		}
	}
}
