using Unity.Mathematics;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;

public class TutorialBook : MonoBehaviour, IPointerClickHandler
{
    public static TutorialBook Instance { get; private set; } // Singleton

    public GameObject bookPanel;
    public GameObject[] pages;
    public GameObject currentPage;
    public int pageIndex;
    public bool bookIsOpen;

    private RectTransform bookTransform;

    // private void Update()
    // {
    //     bookTransform = bookPanel.GetComponent<RectTransform>();
    //     if (Mouse.current.leftButton.wasPressedThisFrame && bookIsOpen)
    //     {
    //         Vector2 mousePosition = Mouse.current.position.ReadValue();

    //         if (!RectTransformUtility.RectangleContainsScreenPoint(bookTransform, mousePosition, null))
    //         {
    //             CloseBook();
    //         }
    //     }
    // }

    private void Awake()
    {
        if (Instance == null) Instance = this;
        else Destroy(gameObject);   // make only 1 instance
    }

    public void ShowBook()
    {
        if (BudgetedOrderList.Instance.notesIsOpen)
        {
            BudgetedOrderList.Instance.CloseNotes();
        }
        bookPanel.SetActive(true);
        pageIndex = 0;
        pages[0].SetActive(true);
        currentPage = pages[0];
        bookIsOpen = true;
    }

    public void CloseBook()
    {
        bookPanel.SetActive(false);
        currentPage.SetActive(false);
        bookIsOpen = false;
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
        if (!bookIsOpen)
        {
            ShowBook();
        }
        else
        {
            CloseBook();
        }
    }

}
