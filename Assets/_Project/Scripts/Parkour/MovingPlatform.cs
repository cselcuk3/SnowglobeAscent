// Written with Antigravity (Gemini); reviewed/edited for Snowglobe Ascent: Waypoint ping-pong MovingPlatform implementing IPlatformCarrier for clean player carry.
using UnityEngine;

namespace SnowglobeAscent
{
    public class MovingPlatform : MonoBehaviour, IPlatformCarrier
    {
        [SerializeField] private Vector3 offsetEnd = new Vector3(0f, 0f, 6f);
        [SerializeField] private float speed = 2.2f;
        [SerializeField] private float pauseAtEnds = 0.5f;

        public Vector3 FramePositionDelta => _frameDelta;
        public float FrameYawDeltaDegrees => 0f;
        public Vector3 RotationPivotWorld => transform.position;

        private Vector3 _startPos;
        private Vector3 _endPos;
        private Vector3 _frameDelta;
        private float _t;
        private int _dir = 1;
        private float _pauseTimer;

        public void Configure(Vector3 travelOffset, float moveSpeed, float endPause = 0.4f)
        {
            offsetEnd = travelOffset;
            speed = moveSpeed;
            pauseAtEnds = endPause;
        }

        private void Start()
        {
            _startPos = transform.position;
            _endPos = _startPos + offsetEnd;
        }

        private void Update()
        {
            if (GameManager.Instance != null && GameManager.Instance.CurrentState == GameState.Paused)
            {
                _frameDelta = Vector3.zero;
                return;
            }

            Vector3 prev = transform.position;

            if (_pauseTimer > 0f)
            {
                _pauseTimer -= Time.deltaTime;
                _frameDelta = Vector3.zero;
                return;
            }

            float dist = Vector3.Distance(_startPos, _endPos);
            if (dist < 0.05f) return;

            float effSpeed = speed * Mathf.Abs(WorldModifiers.ObstacleSpeedMult);
            if (effSpeed < 0.05f)
            {
                _frameDelta = Vector3.zero;
                return;
            }

            _t += (_dir * effSpeed / dist) * Time.deltaTime;
            if (_t >= 1f)
            {
                _t = 1f;
                _dir = -1;
                _pauseTimer = pauseAtEnds;
            }
            else if (_t <= 0f)
            {
                _t = 0f;
                _dir = 1;
                _pauseTimer = pauseAtEnds;
            }

            float smoothT = Mathf.SmoothStep(0f, 1f, _t);
            transform.position = Vector3.Lerp(_startPos, _endPos, smoothT);
            _frameDelta = transform.position - prev;
        }
    }
}
