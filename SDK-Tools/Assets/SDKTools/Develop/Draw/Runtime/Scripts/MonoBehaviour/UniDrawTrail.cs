using UnityEngine;

namespace SDKTools.Draw
{
    public class UniDrawTrail : MonoBehaviour
    {
        #region Inspector

        [SerializeField]
        private int m_CountFrame = 90;

        public int CountFrame
        {
            get => m_CountFrame;
            set
            {
                m_CountFrame = value;
                Positions.MaxItemCount = value;
            }
        }

        [SerializeField]
        private Color m_Color = Color.white;

        #endregion Inspector

        public LimitedList<Vector3> Positions { get; } = new LimitedList<Vector3>();

        private void Start()
        {
            Positions.MaxItemCount = CountFrame;
        }

        private void Update()
        {
            Positions.Add(transform.position);

            UniDraw.DrawOneStroke(Positions, m_Color);
        }
    }
}