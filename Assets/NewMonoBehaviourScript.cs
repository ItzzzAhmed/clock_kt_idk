using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class TimerController : MonoBehaviour
{
    [Header("Настройки таймера")]
    [SerializeField] private float timerDuration = 10f; 
    [SerializeField] private Image clockImage; 
    [SerializeField] private Button startButton; 
    [SerializeField] private TMP_Text counterText; 
    
    private float currentTime;
    private bool isTimerRunning;
    private int launchCount;
    
    void Start()
    {
        // Инициализация
        clockImage.fillAmount = 1f;
        currentTime = timerDuration;
        isTimerRunning = false;
        launchCount = 0;
        UpdateCounterText();
        
        //событие кнопки
        startButton.onClick.AddListener(StartTimer);
    }
    
    void Update()
    {
        if (isTimerRunning)
        {
            // Обновление времени
            currentTime -= Time.deltaTime;
            
            // Обновление визуал 
            clockImage.fillAmount = currentTime / timerDuration;
            
            // Проверерка завершения таймера
            if (currentTime <= 0f)
            {
                TimerComplete();
            }
        }
    }
    
    private void StartTimer()
    {
        if (!isTimerRunning)
        {
            isTimerRunning = true;
            currentTime = timerDuration;
            startButton.interactable = false; // Блокировка кнопки в таймере
        }
    }
    
    private void TimerComplete()
    {
        isTimerRunning = false;
        clockImage.fillAmount = 1f; // Возвращение полное заполнение
        currentTime = timerDuration;
        
        // Увеличение счетчика и обновление текста
        launchCount++;
        UpdateCounterText();
        
        // Разблокировка кнопки для следующего запуска
        startButton.interactable = true;
    }
    
    private void UpdateCounterText()
    {
        if (counterText != null)
        {
            counterText.text = launchCount.ToString();
        }
    }
    
    // Для сброса счетчика хз
    public void ResetCounter()
    {
        launchCount = 0;
        UpdateCounterText();
    }
}