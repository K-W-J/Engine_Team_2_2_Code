using System.Collections.Generic;
using Ami.BroAudio;
using Code.Entities;
using EventSystem;
using UnityEngine;

namespace Code.Units.UnitStatusEffects
{
    public enum StatusEffectType
    {
        None = -1,
        
        DEFAULT,
        FREEZE,
        STUN,
        
        Max
    }
    
    public class UnitStatusEffect : MonoBehaviour, IEntityComponent
    {
        [SerializeField] private StatusEffectSo[] statusEffectData;
        [SerializeField] private GameEventChannelSO soundChannel;

        private Dictionary<StatusEffectType, StatusEffectSo> _statusEffectDict;

        public StatusEffectSo CurrentStatusEffectData { get; private set; }
        public StatusEffectType StatusType { get; private set; }
        public float Duration { get; private set; }
        
        public bool IsDefaultStatus => StatusType == StatusEffectType.DEFAULT;

        public void Initialize(Entity entity)
        {
            _statusEffectDict = new Dictionary<StatusEffectType, StatusEffectSo>();

            foreach (var data in statusEffectData)
            {
                if (data != null && !_statusEffectDict.ContainsKey(data.statusEffectType))
                {
                    _statusEffectDict.Add(data.statusEffectType, data);
                }
            }

            StatusType = StatusEffectType.DEFAULT;
        }
        
        public void ApplyStatusEffect(StatusEffectType statusEffectType, float duration = 0)
        {
            if (_statusEffectDict.TryGetValue(statusEffectType, out StatusEffectSo data))
            {
                CurrentStatusEffectData = data;
            }
            else if (statusEffectType != StatusEffectType.DEFAULT)
            {
                Debug.LogWarning($"{statusEffectType}에 해당하는 StatusEffectSo 데이터가 없습니다.");
            }

            StatusType = statusEffectType;
            Duration = duration;
        }
    }
}