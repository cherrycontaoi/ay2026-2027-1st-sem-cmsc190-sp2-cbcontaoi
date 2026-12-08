using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;

public class BudgetedOrderList : MonoBehaviour, IPointerClickHandler
{

    public static BudgetedOrderList Instance { get; private set; } // Singleton

    public GameObject notesPanel;
    public GameObject[] pages;
    public GameObject currentPage;
    public int pageIndex;
    public bool notesIsOpen;

    private RectTransform notesTransform;

    // private void Update()
    // {
    //     notesTransform = notesPanel.GetComponent<RectTransform>();
    //     if (Mouse.current.leftButton.wasPressedThisFrame && notesIsOpen)
    //     {
    //         Vector2 mousePosition = Mouse.current.position.ReadValue();

    //         if (!RectTransformUtility.RectangleContainsScreenPoint(notesTransform, mousePosition, null))
    //         {
    //             CloseNotes();
    //         }
    //     }
    // }

    private void Awake()
    {
        if (Instance == null) Instance = this;
        else Destroy(gameObject);   // make only 1 instance
    }

    public void ShowNotes()
    {
        if (TutorialBook.Instance.bookIsOpen)
        {
            TutorialBook.Instance.CloseBook();
        }
        notesIsOpen = true;
        notesPanel.SetActive(true);
        pageIndex = 0;
        pages[0].SetActive(true);
        currentPage = pages[0];
    }

    public void CloseNotes()
    {
        notesPanel.SetActive(false);
        currentPage.SetActive(false);
        notesIsOpen = false;
    }

    public void ShowNextPage()
    {
        pageIndex++;
        currentPage.SetActive(false);
        pages[pageIndex].SetActive(true);
        currentPage = pages[pageIndex];
    }

    public void ShowPreviousPage()
    {
        pageIndex--;
        currentPage.SetActive(false);
        pages[pageIndex].SetActive(true);
        currentPage = pages[pageIndex];
    }

    public void OnPointerClick(PointerEventData eventData)
    {
        if (!notesIsOpen)
        {
            ShowNotes();
        }
        else
        {
            CloseNotes();
        }
        
    }
}
