using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UI;

public class HealthBarView : MonoBehaviour
{
    [SerializeField] private Image healthFill;
    [SerializeField] private RectTransform uiRect;
    private RectTransform parentRect;
    private Camera mainCamera;
    private CharacterMain target;
    private void Awake()
    {
        if (uiRect == null)
            uiRect = GetComponent<RectTransform>();

        mainCamera = Camera.main;
    }

    public void Bind(CharacterMain character)
    {
        // 이전 대상이 있다면 이벤트 연결 해제
        if (target != null)
        {
            target.OnHealthChanged -= UpdateHealth;
        }
        // 새 대상 연결
        target = character;

        // 체력 변화 이벤트 구독
        target.OnHealthChanged += UpdateHealth;
        parentRect = transform.parent as RectTransform;
        // 최초 체력 표시
        UpdateHealth(target.GetCurrentHP(), target.GetMaxHP());
    }
    
    private void LateUpdate()
    {
        if (target == null || mainCamera == null || parentRect == null)
            return;

        Vector3 worldPosition =
            target.transform.position + Vector3.up * 0.8f;

        Vector3 screenPosition =
            mainCamera.WorldToScreenPoint(worldPosition);

        // 카메라 뒤에 있다면 표시하지 않음
        if (screenPosition.z <= 0f)
        {
            uiRect.gameObject.SetActive(false);
            return;
        }

        // Screen Space - Overlay Canvas 기준
        RectTransformUtility.ScreenPointToLocalPointInRectangle(
            parentRect,
            screenPosition,
            null,
            out Vector2 localPosition
        );

        uiRect.anchoredPosition = localPosition;
    }
    private void UpdateHealth(float current, float max)
    {
        //Debug.Log($"hp 수정.");
        healthFill.fillAmount = max > 0f
            ? Mathf.Clamp01(current / max)
            : 0f;
    }
    private void OnDestroy()
    {
        if (target != null)
        {
            target.OnHealthChanged -= UpdateHealth;
        }
    }
}