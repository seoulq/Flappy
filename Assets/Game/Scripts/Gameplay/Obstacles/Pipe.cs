using UnityEngine;
using Zenject;

namespace FlappyBird.Gameplay.Obstacles
{
    public class Pipe : MonoBehaviour
    {
        [SerializeField] private Transform _topPipe;
        [SerializeField] private Transform _bottomPipe;
        [SerializeField] private PipeScoreTrigger _scoreTrigger;
        
        private float _topHeight;
        private float _bottomHeight;
        
        public PipeScoreTrigger ScoreTrigger => _scoreTrigger;

        private void Awake()
        {
            _topHeight = _topPipe.GetComponent<SpriteRenderer>().bounds.size.y;
            _bottomHeight = _bottomPipe.GetComponent<SpriteRenderer>().bounds.size.y;
        }
        
        public void Configure(float gapCenterY, float gapSize)
        {
            float halfGap = gapSize / 2f;
            
            float topEdge = gapCenterY + halfGap;
            _topPipe.localPosition = new Vector3(0f, topEdge + _topHeight / 2f, 0f);

            float bottomEdge = gapCenterY - halfGap;
            _bottomPipe.localPosition = new Vector3(0f, bottomEdge - _bottomHeight / 2f, 0f);

            _scoreTrigger.transform.localPosition = new Vector3(0f, gapCenterY, 0f);
            _scoreTrigger.Reset();
        }
    }
}