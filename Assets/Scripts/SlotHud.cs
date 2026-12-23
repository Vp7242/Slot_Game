using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class SlotHud : MonoBehaviour
{
    [SerializeField] private TMP_Text creditsText, betText, messageText;
    [SerializeField] private Button leverButton, betDownButton, betUpButton;
    [SerializeField] private Button yesButton, noButton, closeButton;
    [SerializeField] private GameObject popup, leverUp, leverDown;

    public event Action SpinPressed, RestartPressed;
    public event Action<int> BetChanged; // -1 or +1

    private void Awake()
    {
        leverButton.onClick.AddListener(() => SpinPressed?.Invoke());
        betDownButton.onClick.AddListener(() => BetChanged?.Invoke(-1));
        betUpButton.onClick.AddListener(() => BetChanged?.Invoke(1));
        yesButton.onClick.AddListener(() =>
        {
            ShowPopup(false);
            RestartPressed?.Invoke();
        });
        noButton.onClick.AddListener(() => ShowPopup(false));
        closeButton.onClick.AddListener(() => ShowPopup(false));
    }

    public void Refresh(int credits, int bet)
    {
        creditsText.text = $"CREDITS\n{credits}";
        betText.text = $"BET {bet}";
    }

    public void SetMessage(string message) => messageText.text = message;

    public void ShowPopup(bool show) => popup.SetActive(show);

    public void SetSpinning(bool spinning)
    {
        leverButton.interactable = !spinning;
        betDownButton.interactable = !spinning;
        betUpButton.interactable = !spinning;
        leverUp.SetActive(!spinning);
        leverDown.SetActive(spinning);
    }
}