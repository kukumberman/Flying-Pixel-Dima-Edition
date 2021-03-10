using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class EndWindow : BaseWindow
{
    public event System.Action OnGameContinued;

    [Header("End Window")]
    //[SerializeField] private int waitAmount = 2;
    [SerializeField] private CurrencyEntity currencyEntity = null;

    [Header("UI")]
    [SerializeField] private GameObject continueContent = null;
    [SerializeField] private GameObject finishContent = null;
    [SerializeField] private TextMeshProUGUI currencyLabel = null;
    [SerializeField] private Image currencyImage = null;

    [Header("Wallets")]
    [SerializeField] private UserWallet userWallet = null;
    [SerializeField] private GameplayWallet gameplayWallet = null;

    private PlayerController playerController = null;
    private PlayerCollision playerCollision = null;

    private int deathCount = 0;

    private bool isGameplayState = true;

    private void Awake()
    {
        playerController = FindObjectOfType<PlayerController>();
        playerCollision = FindObjectOfType<PlayerCollision>();

        currencyImage.sprite = FindObjectOfType<Storage>().CurrencyDatabase.GetSprite(currencyEntity.Name);

        ChangeState(false);
    }

    private void OnEnable()
    {
        playerCollision.OnBladeCollision += OnBladeCollision;
    }

    private void OnDisable()
    {
        playerCollision.OnBladeCollision -= OnBladeCollision;
    }

    private void OnBladeCollision()
    {
        if (isGameplayState)
        {
            isGameplayState = false;

            deathCount += 1;
            currencyEntity.Amount = (int)Mathf.Pow(2, deathCount - 1);
            currencyLabel.text = currencyEntity.Amount.ToString();

            ChangeState(true);
        }
    }

    public override void ChangeState(bool active)
    {
        // todo: using animation

        content.SetActive(active);

        if (active)
        {
            bool enoughMoney = userWallet.HasEnoughMoney(currencyEntity);

            continueContent.SetActive(enoughMoney);
            finishContent.SetActive(!enoughMoney);

            if (!enoughMoney)
            {
                Debug.Log("недостаточно деняг");
            }
        }
    }

    public void OnClickContinue()
    {
        userWallet.Subtract(currencyEntity);

        ChangeState(false);

        playerController.ContinuePlaying();

        isGameplayState = true;
    }
}
