using System;
using FlappyBird.Core.Signals;
using UnityEngine;
using Zenject;

namespace FlappyBird.Gameplay.Obstacles
{
    public class Pipe : MonoBehaviour
    {
        [SerializeField] private Transform _topPipe;
        [SerializeField] private Transform _bottomPipe;
        [SerializeField] private PipeScoreTrigger _scoreTrigger;
        
        private SignalBus _signalBus;
        
        public PipeScoreTrigger ScoreTrigger => _scoreTrigger;

        [Inject]
        public void Construct(SignalBus signalBus)
        {
            _signalBus = signalBus;
        }
        
        public void Configure(float gapCenterY, float gapSize)
        {
            float halfGap = gapSize / 2f;

            float topHeight = _topPipe.GetComponent<SpriteRenderer>().bounds.size.y;
            float bottomHeight = _bottomPipe.GetComponent<SpriteRenderer>().bounds.size.y;

            float topEdge = gapCenterY + halfGap;
            _topPipe.localPosition = new Vector3(0f, topEdge + topHeight / 2f, 0f);

            float bottomEdge = gapCenterY - halfGap;
            _bottomPipe.localPosition = new Vector3(0f, bottomEdge - bottomHeight / 2f, 0f);

            _scoreTrigger.transform.localPosition = new Vector3(0f, gapCenterY, 0f);
            _scoreTrigger.Reset();
        }
    }
}