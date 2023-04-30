using Cysharp.Threading.Tasks;
using System;
using UniRx;
using UnityEngine;

namespace Yggdrasill.Develop
{
    public interface IUniConsoleItem : IDisposable
    {
        Color Color { get; set; }

        UniTask OnDisposing { get; }

        bool Disposed { get; }
    }
}