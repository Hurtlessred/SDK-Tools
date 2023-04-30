using UniRx;
using UnityEngine;

namespace Yggdrasill.Draw
{
    public class UniDrawTrail : MonoBehaviour
    {
        #region Inspector

        [SerializeField]
        private IntReactiveProperty m_CountFrame = new IntReactiveProperty(90);

        [SerializeField]
        private Color m_Color = Color.white;

        #endregion Inspector

        public LimitedList<Vector3> Positions { get; } = new LimitedList<Vector3>();

        private void Start()
        {
             m_CountFrame.Subscribe(x => Positions.MaxItemCount = x);
        }

        private void Update()
        {
            Positions.Add(transform.position);

            UniDraw.DrawOneStroke(Positions, m_Color);
        }
    }
}