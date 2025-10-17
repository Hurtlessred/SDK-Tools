using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;

namespace SDKTools.Popup
{
    public interface IUniPopupHandler
    {
        void OnHandleLost(IUniPopupItem item);
    }

    public interface IUniPopupItem : IHasGameObject
    {
        bool IsOpened { get; }

        void Open(IUniPopupHandler handler, Vector2 position);

        void Open(IUniPopupHandler handler);

        void Close(IUniPopupHandler handler);

        void Close();

        void Switch(IUniPopupHandler handler, Vector2 position);

        void Switch(IUniPopupHandler handler);

        bool CheckInside(RaycastResult target);
    }

    public interface IUniPopupTextItem : IUniPopupItem
    {
        string Text { get; set; }
    }
}