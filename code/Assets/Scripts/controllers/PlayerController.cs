
using UnityEngine;
using UnityEditor;
using UnityEngine.InputSystem;

public class PlayerController : MonoBehaviour
{
    public static PlayerController Instance { get; private set; } // Singleton
    private Camera mainCamera;
    public GameObject dialoguePanel;
    public bool choosingDialogueOption;

    // private void Start()
    // {
    //     Pencil.Instance.DeactivatePencil();
    //     Eraser.Instance.DeactivateEraser();
    // }

    private void Awake()
    {
        mainCamera = Camera.main;
        if (Instance == null) Instance = this;
        else Destroy(gameObject);   // make only 1 instance
    }

    public void Update()
    {
        if(!Mouse.current.leftButton.wasPressedThisFrame) return;

        var rayHit = Physics2D.GetRayIntersection(mainCamera.ScreenPointToRay(Mouse.current.position.ReadValue()));

        if (!rayHit.collider) return;

        // if(rayHit.collider.gameObject.name == "Pencil" && LevelController.Instance.currentLevel.levelType != LevelType.PreTest && !choosingDialogueOption) {
        //     // Debug.Log("pencil");
        //     Pencil.Instance.ActivatePencil();
        //     Eraser.Instance.canActivate = false;
        //     // eraser.DeactivateEraser();
        // }
        // else if(rayHit.collider.gameObject.name == "Eraser" && LevelController.Instance.currentLevel.levelType != LevelType.PreTest && !choosingDialogueOption)
        // {
        //     if (!Pencil.Instance.isActive)
        //     {
        //         Eraser.Instance.canActivate = true;
        //     }
        //     Eraser.Instance.ActivateEraser();
        //     // pencil.DeactivatePencil();
        // }
        else if(rayHit.collider.gameObject.CompareTag("PlasticBag"))
        {
            if (PauseController.IsGamePaused) return;
            CounterDisplayController.Instance.ChoosePlasticBag(rayHit.collider.gameObject.name);
            Debug.Log(rayHit.collider.gameObject.name);
        }

    }

    public void OnInteract(InputAction.CallbackContext context)
    {        
        RectTransform dialogueRectTransform = dialoguePanel.GetComponent<RectTransform>();
        // RectTransform noteRectTransform = notesPanel.GetComponent<RectTransform>();

        Customer customer = FindAnyObjectByType<Customer>();

        if (context.performed)
        {
            Vector2 mousePosition = Mouse.current.position.ReadValue();

            // if clicked on the dialogue box
            bool isDialoguePanelActive = RectTransformUtility.RectangleContainsScreenPoint(dialogueRectTransform, mousePosition, null);

            // if clicked on the create note panel (which can overlap with dialogue box)
            // bool isNotePanelActive = notesPanel.activeInHierarchy && RectTransformUtility.RectangleContainsScreenPoint(noteRectTransform, mousePosition, null);

            // prevents dialogue from moving on if note panel is on top of it and player clicked
            // if (isDialoguePanelActive && !isNotePanelActive && customer != null && dialoguePanel.activeInHierarchy)
            if (isDialoguePanelActive && customer != null && dialoguePanel.activeInHierarchy)
            {
                customer.Interact();   
            }
            
        }
    }

}
