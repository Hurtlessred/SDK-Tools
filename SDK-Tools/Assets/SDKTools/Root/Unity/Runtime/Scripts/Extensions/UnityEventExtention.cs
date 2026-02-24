using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

namespace SDKTools
{
	public static class UnityEventExtention
	{
		public static IDisposable Read(this Slider.SliderEvent e, UnityAction<float> action)
		{
			 e.AddListener(action);

			return ValueDisposable.Create(e, action, (e, action) => e.RemoveListener(action));
		}
	}
}