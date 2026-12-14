using UnityEngine;

namespace PublicPortfolio.Samples
{
    // Test2006_2D의 Raycast/OverlapCircle 지면 감지 개념을 공개용으로 재작성했습니다.
    [DisallowMultipleComponent]
    public sealed class GroundSensor2D : MonoBehaviour
    {
        public enum SensorType { Raycast, OverlapCircle }

        [SerializeField] private SensorType m_type = SensorType.Raycast;
        [SerializeField] private LayerMask m_groundLayer;
        [SerializeField, Min(0.001f)] private float m_checkDistance = 0.1f;
        [SerializeField, Min(0.001f)] private float m_checkRadius = 0.1f;

        public bool IsGrounded => CheckGround();

        public bool CheckGround()
        {
            Vector2 origin = transform.position;
            if (m_type == SensorType.Raycast)
            {
                return Physics2D.Raycast(origin, Vector2.down,
                    m_checkDistance, m_groundLayer).collider != null;
            }

            return Physics2D.OverlapCircle(origin, m_checkRadius, m_groundLayer) != null;
        }

        private void OnDrawGizmosSelected()
        {
            Gizmos.color = CheckGround() ? Color.green : Color.red;
            if (m_type == SensorType.Raycast)
            {
                Gizmos.DrawLine(transform.position,
                    transform.position + Vector3.down * m_checkDistance);
            }
            else
            {
                Gizmos.DrawWireSphere(transform.position, m_checkRadius);
            }
        }
    }
}
