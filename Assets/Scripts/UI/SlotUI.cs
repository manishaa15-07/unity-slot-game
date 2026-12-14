using System.Collections;
using UnityEngine;
using UnityEngine.UI;

/// <summary>Display and input only; rules live in SlotMachine.</summary>
public class SlotUI : MonoBehaviour
{
    [SerializeField] private SlotMachine machine;
    [SerializeField] private Text balanceText, betText, messageText;
    [SerializeField] private Button spinButton, leverButton, betDown, betUp, infoButton, closeInfo, yesButton, noButton;
    [SerializeField] private GameObject paytable, restartPopup;
    [SerializeField] private Image lever;
    [SerializeField] private Sprite leverUp, leverDown;

    private void Start()
    {
        spinButton.onClick.AddListener(machine.Spin);
        leverButton.onClick.AddListener(machine.Spin);
        betDown.onClick.AddListener(() => machine.ChangeBet(-1));
        betUp.onClick.AddListener(() => machine.ChangeBet(1));
        infoButton.onClick.AddListener(() => paytable.SetActive(true));
        closeInfo.onClick.AddListener(() => paytable.SetActive(false));
        yesButton.onClick.AddListener(() => { restartPopup.SetActive(false); machine.Restart(); messageText.text = "Good luck!"; });
        noButton.onClick.AddListener(() => restartPopup.SetActive(false));
        machine.StateChanged += Refresh;
        machine.Wallet.Changed += Refresh;
        machine.SpinStarted += () => { messageText.text = "Spinning..."; StartCoroutine(PullLever()); };
        machine.SpinFinished += ShowResult;
        Refresh();
    }

    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.Space) && !paytable.activeSelf && !restartPopup.activeSelf) machine.Spin();
    }

    private void Refresh()
    {
        balanceText.text = "BALANCE\n" + machine.Wallet.Balance;
        betText.text = machine.FreeSpins > 0 ? "FREE x" + machine.FreeSpins : "BET\n" + machine.Bet;
        spinButton.interactable = leverButton.interactable = machine.CanSpin;
        betDown.interactable = betUp.interactable = !machine.IsSpinning && machine.FreeSpins == 0;
    }

    private void ShowResult(int won, int bonus)
    {
        messageText.text = bonus > 0 ? $"JACKPOT! +{won} and {bonus} free spins"
            : won > 0 ? $"YOU WIN {won}!" : "No match, try again";
        if (won > 0) StartCoroutine(Pulse(messageText.transform));
        if (machine.IsBroke) restartPopup.SetActive(true);
    }

    private IEnumerator PullLever()
    {
        lever.sprite = leverDown;
        yield return new WaitForSeconds(0.35f);
        lever.sprite = leverUp;
    }

    private IEnumerator Pulse(Transform target)
    {
        for (float t = 0f; t < 1.5f; t += Time.deltaTime)
        {
            target.localScale = Vector3.one * (1f + 0.2f * Mathf.Abs(Mathf.Sin(t * 8f)));
            yield return null;
        }
        target.localScale = Vector3.one;
    }
}
