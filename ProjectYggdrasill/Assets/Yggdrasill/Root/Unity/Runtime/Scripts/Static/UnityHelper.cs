using Cysharp.Threading.Tasks;
using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace Yggdrasill
{
    public static class UnityHelper
    {
        public static async UniTask DisableOneTimeAsync(this Selectable selectable, TimeSpan duration)
        {
            selectable.interactable = false;

            await UniTask.Delay(duration, cancellationToken:selectable.GetCancellationTokenOnDestroy());

            selectable.interactable = true;
        }
    }
}