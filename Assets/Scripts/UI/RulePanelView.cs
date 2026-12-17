using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class RulePanelView : MonoBehaviour
{
    [SerializeField] private TMP_Text ruleText;
    [SerializeField] private TMP_Text ruleIndexText;

    [SerializeField] private Button previousButton;
    [SerializeField] private Button nextButton;

    private CharacterAI currentAI;
    private int currentRuleIndex = 0;


    [SerializeField] private TMP_Text characterNameText;
    public void Bind(CharacterMain character)
    {
        characterNameText.text = character.name;

        currentAI = character.GetComponent<CharacterAI>();
        
        currentRuleIndex = 0;
        RefreshRule();
    
        // 1. CharacterMain에서 규칙 목록 가져오기
        // 2. 각 규칙을 읽기 쉬운 문자열로 변환
        // 3. 문자열들을 줄바꿈으로 연결
        // 4. ruleListText.text에 대입


        gameObject.SetActive(true);
    }
    
    public void Hide()
    {
        gameObject.SetActive(false);
    }

    private void RefreshRule()
    {
        if (currentAI == null || currentAI.RuleCount == 0)
        {
            ruleText.text = "등록된 규칙 없음";
            ruleIndexText.text = "규칙 0 / 0";

            previousButton.interactable = false;
            nextButton.interactable = false;
            return;
        }
    
        ruleText.text = currentAI.GetRuleDescription(currentRuleIndex);

        ruleIndexText.text =
            $"규칙 {currentRuleIndex + 1} / {currentAI.RuleCount}";

        
        /*
        previousButton.interactable = currentRuleIndex > 0;
        nextButton.interactable =
            currentRuleIndex < currentAI.RuleCount - 1;
        */
    }

    public void OnPreviousClicked()
    {
        if (currentAI == null || currentRuleIndex <= 0)
            return;

        currentRuleIndex--;
        RefreshRule();
    }

    public void OnNextClicked()
    {
        if (currentAI == null ||
            currentRuleIndex >= currentAI.RuleCount - 1)
            return;

        currentRuleIndex++;
        RefreshRule();
    }

    public void TestButton()
    {
        Debug.Log("버튼 클릭 성공!");
    }
}