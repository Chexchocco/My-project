using UnityEngine;

// DistanceCondition.cs
[CreateAssetMenu(fileName = "DistanceCondition", menuName = "AI/Conditions/Distance")]
public class DistanceCondition : AICondition
{
    public override AIConfigType ConfigType => AIConfigType.Comparison;
   
    protected override bool CheckCondition(CharacterMain owner, CharacterMain target,  AIConditionConfig conditionConfig)
    {
        
        if (target == null) return false;
        float distance = Vector3.Distance(owner.transform.position, target.transform.position);
        
        // param.GetFloatValue()를 호출하면, 인스펙터 설정에 따라
        // 유저가 입력한 '5'가 나올 수도 있고, 내 유닛의 'attackRange' 값이 나올 수도 있습니다!
        float compareDistance = conditionConfig.valueParam.GetFloatValue(owner, target);
        
        switch (conditionConfig.compareType)
        {
            case CompareType.Less:
                return distance < compareDistance;

            case CompareType.LessOrEqual:
                return distance <= compareDistance;

            case CompareType.Greater:
            
                return distance > compareDistance;

            case CompareType.GreaterOrEqual:
            
                return distance >= compareDistance;
        }
        Debug.Log("거리 조건 오류");
        return false;
    }

    public override string GetDescription(AIConditionConfig conditionConfig)
    {
        string compareText = conditionConfig.compareType switch
        {
            CompareType.Less => "미만",
            CompareType.LessOrEqual => "이하",
            CompareType.Greater=> "초과",
            CompareType.GreaterOrEqual => "이상",
            _ => "미설정"
        };

        string distanceText = conditionConfig.valueParam.GetDescription();

        return $"대상과의 거리가 {distanceText} {compareText}";
    }

}