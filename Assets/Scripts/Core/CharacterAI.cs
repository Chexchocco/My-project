    using System.Collections.Generic;
    using UnityEngine;

    [System.Serializable]
    public class AIBehaviorRule
    {
        [Header("조건부")]
        public AITargetSelector conditionTarget;
        public AITargetConfig conditionTargetConfig;
        public AICondition condition;
        public AIConditionConfig conditionConfig;

        [Header("행동부")]
        public AITargetSelector actionTarget;
        public AITargetConfig actionTargetConfig;

        public AIAction action;
        public AIActionConfig actionConfig;



        public string GetDescription()
        {
            string conditionDescription =
                condition != null
                    ? condition.GetDescription(conditionConfig)
                    : "조건 없음";

            
            string conditionTargetDescription =
                conditionTarget != null
                    ? conditionTarget.GetDescription(conditionTargetConfig)
                    : "행동 없음";


            //일단 조건부만 
            string actionDescription =
                action != null
                    ? action.GetDescription(actionConfig)
                    : "행동 없음";
                
            
            string actionTargetDescription =
                actionTarget != null
                    ? actionTarget.GetDescription(actionTargetConfig)
                    : "행동 없음";

            return $"조건: {conditionDescription} + 대상: {conditionTargetDescription}\n행동: {actionDescription} + 대상 {actionTargetDescription}";
        }


    }   
    public class CharacterAI : MonoBehaviour
    {
        public CharacterMain owner;
        public List<AIBehaviorRule> rules = new List<AIBehaviorRule>();


        public int RuleCount => rules.Count;
        
        private void Awake()
        {
            if (owner == null) owner = GetComponent<CharacterMain>();
        }

        private void Update()
        {
            if (owner == null || owner.currentHp <= 0) return;

            foreach (var rule in rules)
            {
                if (rule.condition == null || rule.action == null) continue;
                
                
                Debug.Log("조건 탐색");
                // 조건 타겟 탐색기를 넘겨서 체크
                if (rule.condition.CanExecute(owner, rule.conditionTarget, rule.conditionTargetConfig, rule.conditionConfig))
                {
                    Debug.Log("행동 되는지 체크");
                    if(rule.action.Execute(owner, rule.actionTarget,rule.actionTargetConfig,rule.actionConfig) == AIAction.AIActionResult.Failed)
                    {
                        
                        Debug.Log("행동 이행 불가 다음 규칙탐색");
                        // 행동 실패 -> 다음 규칙을 위해 continue?
                        continue;
                    }
                    
                        Debug.Log("행동 이행");
                    // 행동 중 혹은 성공 ㅇㅋ
                    break; 
                }
                Debug.Log("조건 아행 불가 다음조건");
            }
        }

        public string GetRuleDescription(int index)
        {
            if (index < 0 || index >= rules.Count)
                return "존재하지 않는 규칙";

            return rules[index].GetDescription();
        }
        

    }