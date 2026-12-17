using UnityEngine;
using UnityEngine.InputSystem;
public class CharacterSelectionManager : MonoBehaviour
{
    [SerializeField] private Camera mainCamera;
    [SerializeField] private LayerMask selectableLayers;
    [SerializeField] private RulePanelView rulePanel;
    public CharacterMain SelectedCharacter { get; private set; }

    private void Start()
    {
        if(rulePanel != null)
        {
            rulePanel.Hide();
        }
    }
    private void Update()
    {
        if (Mouse.current != null &&
            Mouse.current.rightButton.wasPressedThisFrame)
        {
            SelectCharacter();
        }
        
    }

    private void SelectCharacter()
    {
        Vector2 mousePosition = Mouse.current.position.ReadValue();
        Debug.Log("111");
        Ray ray = mainCamera.ScreenPointToRay(mousePosition);
        if (Physics.Raycast(ray, out RaycastHit hit,
                        Mathf.Infinity, selectableLayers))
        {
            CharacterMain character =
                hit.collider.GetComponentInParent<CharacterMain>();
            
            Debug.Log("22");
            if (character != null)
            {
                SelectedCharacter = character;

                Debug.Log($"선택: {character.name}");

                rulePanel.Bind(character);
            }
        }
    }

    private void DeselectCharacter()
    {
        Ray ray = mainCamera.ScreenPointToRay(Input.mousePosition);

        if (Physics.Raycast(ray, out RaycastHit hit,
                            Mathf.Infinity, selectableLayers))
        {
            // Collider가 자식 오브젝트에 있어도 찾을 수 있도록
            CharacterMain character =
                hit.collider.GetComponentInParent<CharacterMain>();

            if (character != null || character.GetTeam() == Team.Player)
            {
                SelectedCharacter = character;
                rulePanel.Hide();
                Debug.Log($"선택한 캐릭터: {character.name}");
            }
        }
    }
}