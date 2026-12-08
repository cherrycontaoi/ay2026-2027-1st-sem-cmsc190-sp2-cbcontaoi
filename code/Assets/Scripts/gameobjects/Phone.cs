using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;

public class Phone : MonoBehaviour, IPointerClickHandler
{
    public static Phone Instance { get; private set; } // Singleton
    public GameObject shadow;
    public GameObject phoneUI;
    public GameObject homepage;
    public GameObject messagingApp;
    public GameObject phoneGuide;

    
    public GameObject lucyConversation;     // creditor
    public GameObject lucyConvoToShow;
    public GameObject noLoanConversation;
    public GameObject hasLoanConversation;
    public GameObject noLoanBranch;
    public GameObject hasLoanBranch;
    public TMP_Text lucyPreview;
    public GameObject lastShownPanelLucy;

    // DELIVERY CONVERSATION
    public GameObject rogerConversation;    // supplier
    public GameObject rogerConvoToShow;
    public GameObject noDeliveryConversation;
    public GameObject hasDeliveryConversation;
    public GameObject noDeliveryBranch; // parent gameobject
    public GameObject hasDeliveryBranch;
    public TMP_Text rogerPreview;
    private GameObject lastShownPanelRoger;

    
    
    public bool phoneIsActive;

    private RectTransform phoneUIRectTransform;

    private void Update()
    {
        phoneUIRectTransform = phoneUI.GetComponent<RectTransform>();
        if (Mouse.current.leftButton.wasPressedThisFrame && phoneIsActive)
        {
            Vector2 mousePosition = Mouse.current.position.ReadValue();

            if (!RectTransformUtility.RectangleContainsScreenPoint(phoneUIRectTransform, mousePosition, null))
            {
                if (!OrderForm.Instance.isActive)
                {
                    ClosePhone();
                }
            }
        }

        if (GameStats.Instance.hasDelivery)
        {
            ChangeRogerLastText();
        }

        if (GameStats.Instance.hasLoan)
        {
            ChangeLucyLastText();
        }
    }

    private void Awake()
    {
        if (Instance == null) Instance = this;
        else Destroy(gameObject);   // make only 1 instance
    }

    // GENERAL FUNCTIONS -------------------------------------------------------
    public void OnPointerClick(PointerEventData eventData)
    {
        OpenPhone();
    }
    
    public void OpenPhone()
    {
        phoneIsActive = true;
        shadow.SetActive(true);
        phoneUI.SetActive(true);
        homepage.SetActive(true);

        messagingApp.SetActive(false);
        lucyConversation.SetActive(false);
        rogerConversation.SetActive(false);

        if (GameStats.Instance.guidesAreOn)
        {
            phoneGuide.SetActive(true);    
        }
        else
        {
            phoneGuide.SetActive(false);    
        }
    }

    public void ClosePhone()
    {
        phoneIsActive = false;
        phoneUI.SetActive(false);
        shadow.SetActive(false);
        homepage.SetActive(false);
        messagingApp.SetActive(false);
        lucyConversation.SetActive(false);
        rogerConversation.SetActive(false);
        phoneGuide.SetActive(false);
    }

    public void OpenMessagingApp()
    {
        messagingApp.SetActive(true);
        homepage.SetActive(false);
        lucyConversation.SetActive(false);
        rogerConversation.SetActive(false);

    }

    public void ShowNextPanel(GameObject nextPanel)
    {
        nextPanel.SetActive(true);
    }

    public void HidePreviousPanel(GameObject previousPanel)
    {
        previousPanel.SetActive(false);
    }

    public void ResetConversationBranch(GameObject branch)  // noDeliveryBranch (parent GO)
    {
        // disable all
        int count = branch.transform.childCount;
        for (int i=0; i<count; i++)
        {
            branch.transform.GetChild(i).gameObject.SetActive(false);
        }
    }

    // LUCY (MONEY LENDING) ------------------------------------------------------
    public void OpenLucyConversation()
    {
        lucyConversation.SetActive(false);
        lucyConversation.SetActive(false);

        if (GameStats.Instance.hasLoan)
        {
            lucyConvoToShow = hasLoanConversation;  // has loan
        }
        else if (!GameStats.Instance.newDay)
        {
            // NewDayNoLoan();
            lucyConvoToShow = lastShownPanelLucy;
        }
        lucyConversation.SetActive(true);
        lucyConvoToShow.SetActive(true);
        rogerConversation.SetActive(false);
        messagingApp.SetActive(false);
    }

    public void NewDayNoLoan()
    {
        ResetConversationBranch(noLoanBranch);
        hasLoanConversation.SetActive(false);
        noLoanConversation.SetActive(true);
        lucyConvoToShow = noLoanConversation;
        lastShownPanelLucy = noLoanConversation;
        rogerPreview.text = "Sabihan mo lang ako.";
    }

    public void ChangeLucyLastText()
    {
        lucyPreview.text = "Maraming salamat po.";
    }

    public void SetLastShownTextLucy(GameObject currentPanel)
    {
        lastShownPanelLucy = currentPanel;
    }

    public void TakeLoan()
    {
        GameStats.Instance.PlayerTookLoan();
    }


    // ROGER (DELIVERY) ------------------------------------------------------------
    public void OpenRogerConversation()
    {
        rogerConversation.SetActive(false);
        rogerConvoToShow.SetActive(false);
        if (GameStats.Instance.hasDelivery)
        {
            rogerConvoToShow = hasDeliveryConversation;
        }
        else
        {
            NewDayNoDelivery();
        }
        rogerConversation.SetActive(true);
        rogerConvoToShow.SetActive(true);
        lucyConversation.SetActive(false);
        messagingApp.SetActive(false);
    }

    public void NewDayNoDelivery()
    {
        ResetConversationBranch(noDeliveryBranch);
        hasDeliveryConversation.SetActive(false);
        noDeliveryConversation.SetActive(true);
        rogerConvoToShow = noDeliveryConversation;
        rogerPreview.text = "Salamat po.";
    }

    public void ChangeRogerLastText()
    {
        rogerPreview.text = "Okay po. Bukas ko po i-dedeliver.";
    }






}
