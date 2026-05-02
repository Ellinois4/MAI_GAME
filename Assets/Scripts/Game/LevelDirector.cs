using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

public class LevelDirector : MonoBehaviour
{
    [SerializeField] TMP_Text enemiesLeftText;
    [SerializeField] GameObject youWinText;

    EnemyCounterHud enemyCounterHud;

    void Awake()
    {
        enemyCounterHud = new EnemyCounterHud(enemiesLeftText, youWinText);
    }

    public void ReportEnemyDelta(int amount)
    {
        enemyCounterHud.Change(amount);
    }

    public void OnRestartPressed()
    {
        int activeSceneIndex = SceneManager.GetActiveScene().buildIndex;
        SceneManager.LoadScene(activeSceneIndex);
    }

    public void OnQuitPressed()
    {
        Application.Quit();
    }
}

public sealed class EnemyCounterHud
{
    const string CounterPrefix = "Enemies Left: ";

    readonly TMP_Text enemiesLeftText;
    readonly GameObject youWinText;
    int enemyCount;

    public EnemyCounterHud(TMP_Text enemiesLeftText, GameObject youWinText)
    {
        this.enemiesLeftText = enemiesLeftText;
        this.youWinText = youWinText;
    }

    public void Change(int amount)
    {
        enemyCount += amount;
        enemiesLeftText.text = CounterPrefix + enemyCount.ToString();

        if (enemyCount <= 0)
        {
            youWinText.SetActive(true);
        }
    }
}
