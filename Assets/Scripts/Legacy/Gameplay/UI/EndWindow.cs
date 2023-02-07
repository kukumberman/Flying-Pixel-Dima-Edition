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

    [Header("Animation")]
    [SerializeField] private AnimatedElementUI[] animatedElements = null;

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

    private ImageFader imageFader = null;

    private void Awake()
    {
        imageFader = FindObjectOfType<ImageFader>();

        playerController = FindObjectOfType<PlayerController>();
        playerCollision = FindObjectOfType<PlayerCollision>();

        currencyImage.sprite = FindObjectOfType<Storage>().CurrencyDatabase.GetSprite(currencyEntity.Name);
    }

    private void Start()
    {
        ChangeState(false, true);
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

            ChangeState(true, false);
        }
    }

    public override void ChangeState(bool active, bool isImmediately)
    {
        // todo: using animation

        //content.SetActive(active);

        for (int i = 0; i < animatedElements.Length; i++)
        {
            animatedElements[i].ChangeState(active, isImmediately);
        }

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

        ChangeState(false, false);

        isGameplayState = true;

        OnGameContinued?.Invoke();

        playerController.ContinuePlaying();
    }

    public void OnClickDeclineContinue()
    {
        continueContent.SetActive(false);
        finishContent.SetActive(true);
    }

    public void OnClickLoadSceneAfterEnd(int sceneIndex)
    {
        userWallet.Add(gameplayWallet);

        imageFader.Fade(1, false, () => SceneLoader.LoadScene(sceneIndex));
    }
}
