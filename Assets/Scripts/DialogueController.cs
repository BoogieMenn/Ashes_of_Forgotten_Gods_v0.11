using System.Collections;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using UnityEngine.SceneManagement;
using UnityEngine.InputSystem;
using UnityEngine.EventSystems; // Для подсветки кнопок

public class DialogueController : MonoBehaviour
{
    [Header("Ссылки на UI")]
    public TextMeshProUGUI playerNameText;
    public TextMeshProUGUI mentorNameText;
    public TextMeshProUGUI dialogueText;

    [Header("Элементы управления")]
    public Button leaveButton;
    public Button choice1Button;
    public Button choice2Button;
    public Button choice3Button;

    private int currentStep = 0;
    private bool canProceed = true;
    private int lastChoice = 0; // Запоминаем выбор игрока

    void Start()
    {
        if (PlayerData.Instance != null)
            playerNameText.text = PlayerData.Instance.PlayerName;
        else
            playerNameText.text = "Искатель";

        mentorNameText.text = "Наставник";

        choice1Button.gameObject.SetActive(false);
        choice2Button.gameObject.SetActive(false);
        choice3Button.gameObject.SetActive(false);
        leaveButton.gameObject.SetActive(false);

        choice1Button.onClick.AddListener(() => ChooseAnswer(1));
        choice2Button.onClick.AddListener(() => ChooseAnswer(2));
        choice3Button.onClick.AddListener(() => ChooseAnswer(3));
        leaveButton.onClick.AddListener(LoadNextScene);

        // Добавляем эффект наведения для кнопок
        AddHoverEffect(choice1Button);
        AddHoverEffect(choice2Button);
        AddHoverEffect(choice3Button);
        AddHoverEffect(leaveButton);

        // Меняем текст кнопки Уйти
        leaveButton.GetComponentInChildren<TextMeshProUGUI>().text = "Спуститься во тьму";

        SetSpeaker(true);
        UpdateText("Итак, остался последний экзамен. Ты выучил всё, чему я тебя учил, и твоя рука тверда. Но здесь, наверху, это ничего не значит. Там, в туннелях, выживает только тот, кто готов идти до конца.");
    }

    void Update()
    {
        if (canProceed)
        {
            bool clickOrSpace = (Mouse.current != null && Mouse.current.leftButton.wasPressedThisFrame) ||
                                (Keyboard.current != null && Keyboard.current.spaceKey.wasPressedThisFrame);
            if (clickOrSpace)
            {
                NextStep();
            }
        }
    }

    void NextStep()
    {
        currentStep++;
        canProceed = false;

        switch (currentStep)
        {
            case 1:
                UpdateText("Сегодня твой первый спуск и твой последний экзамен...");
                canProceed = true;
                break;
            case 2:
                UpdateText("Прежде чем я передам тебе компас... Скажи мне. Почему ты хочешь спуститься во тьму?");
                ShowChoices();
                break;
            case 4:
                SetSpeaker(true);
                // Выводим разный текст в зависимости от выбора (сохранен в lastChoice)
                if (lastChoice == 1)
                    UpdateText("Свет... Многие до тебя говорили так же. Искатели верят в легенду. Но не забывай: тьма не прощает мечтателей. Возьми это.");
                else if (lastChoice == 2)
                    UpdateText("Клятва — это хорошо. Но помни, церкви нужны не твои кости в тоннелях, а твой успех. Береги себя. Возьми это.");
                else
                    UpdateText("Честно. И, пожалуй, самое правильное. Здесь не нужно геройства. Иди, и делай свою работу, и постарайся вернуться живым. Возьми это.");

                canProceed = true;
                break;
            case 5:
                UpdateText("Это реликтовый маяк. Иди за его светом. Он приведет тебя к древней реликвии, когда она будет достаточно близко.  Твоя задача — найти реликвию и вернуться. Не заставляй меня писать новое имя на стене.");
                canProceed = true;
                break;
            case 6:
                canProceed = false;
                SetSpeaker(false);
                ShowLeaveButton();
                break;
        }
    }

    void ShowChoices()
    {
        canProceed = false;
        choice1Button.gameObject.SetActive(true);
        choice2Button.gameObject.SetActive(true);
        choice3Button.gameObject.SetActive(true);

        SetupButton(choice1Button, "Я хочу найти Искру и спасти нас всех. Вывести людей к свету.");
        SetupButton(choice2Button, "Я делаю это ради церкви. Я дал клятву служить.");
        SetupButton(choice3Button, "Я не знаю... Я просто делаю то, чему меня учили всю жизнь.");
    }

    void SetupButton(Button button, string text)
    {
        TextMeshProUGUI tmp = button.GetComponentInChildren<TextMeshProUGUI>();
        tmp.text = text;
        tmp.alignment = TextAlignmentOptions.Left;
        tmp.color = Color.white;
        tmp.margin = new Vector4(50f, 0f, 0f, 0f);
    }

    void ChooseAnswer(int choice)
    {
        lastChoice = choice; // Запоминаем выбор

        choice1Button.gameObject.SetActive(false);
        choice2Button.gameObject.SetActive(false);
        choice3Button.gameObject.SetActive(false);

        canProceed = true;
        SetSpeaker(false); // Говорит Игрок

        switch (choice)
        {
            case 1:
                UpdateText("Я хочу найти Искру и спасти нас всех. Вывести людей к свету.");
                break;
            case 2:
                UpdateText("Я делаю это ради церкви. Я дал клятву служить.");
                break;
            case 3:
                UpdateText("Я не знаю... Я просто делаю то, чему меня учили всю жизнь.");
                break;
        }
        currentStep = 3;
    }

    void ShowLeaveButton()
    {
        leaveButton.gameObject.SetActive(true);
    }

    void UpdateText(string text)
    {
        dialogueText.text = text;
    }

    void SetSpeaker(bool isMentorSpeaking)
    {
        Color yellow = new Color(0.9f, 0.86f, 0f, 1f);
        Color grey = new Color(0.4f, 0.4f, 0.4f, 1f);

        if (isMentorSpeaking)
        {
            mentorNameText.color = yellow;
            playerNameText.color = grey;
        }
        else
        {
            mentorNameText.color = grey;
            playerNameText.color = yellow;
        }
    }

    void LoadNextScene()
    {
        SceneManager.LoadScene("03_Level_01");
    }

    // --- СИСТЕМА ПОДСВЕТКИ ТЕКСТА ---
    void AddHoverEffect(Button button)
    {
        TextMeshProUGUI tmp = button.GetComponentInChildren<TextMeshProUGUI>();
        if (tmp != null)
        {
            // Создаем компонент для обработки наведения
            ButtonHoverEffect hover = button.gameObject.AddComponent<ButtonHoverEffect>();
            hover.Setup(tmp);
        }
    }
}

// Вспомогательный класс для подсветки текста при наведении мыши
public class ButtonHoverEffect : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler
{
    private TextMeshProUGUI textComponent;
    private Color normalColor = new Color(0.7f, 0.7f, 0.7f, 1f); // Серый по умолчанию
    private Color hoverColor = new Color(0.9f, 0.86f, 0f, 1f); // Желтый при наведении

    public void Setup(TextMeshProUGUI tmp)
    {
        textComponent = tmp;
        textComponent.color = normalColor; // Делаем текст серым по умолчанию
    }

    public void OnPointerEnter(PointerEventData eventData)
    {
        if (textComponent != null)
            textComponent.color = hoverColor;
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        if (textComponent != null)
            textComponent.color = normalColor;
    }
}