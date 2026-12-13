using System.Threading.Tasks;
using Cysharp.Threading.Tasks;
using Sirenix.OdinInspector;
using Sirenix.OdinInspector.Editor.Validation;
using Unity.Loading;
using UnityEngine;
using UnityEngine.Assertions;

public class RunController : MonoBehaviour
{
    public Rocket rocket;
    public ScreenArrow screenArrow;
    public LevelCollection currentLevelCollection;

    [SerializeField]
    private LevelController currentLevel;
    private LevelController currentLevelPrefab;
    private int currentLevelInCollectionIndex = 0;

    private void Awake()
    {
        Assert.IsNotNull(rocket);
        rocket.acceptsInputs = false;
    }

    private void Start()
    {
        LoadNextLevel();
    }

    [Button]
    public void LoadNextLevel()
    {
        if (!currentLevelCollection)
        {
            Debug.LogError($"Can't load current level collection because it is null", this);
            return;
        }
        LoadLevel(currentLevelCollection.GetLevelAfter(currentLevelPrefab));
    }

    private void LoadLevel(LevelController levelToLoad)
    {
        if (!levelToLoad)
        {
            Debug.LogError($"Can't load level controller because it is null", this);
            return;
        }
        UnloadCurrentLevel();
        currentLevelPrefab = levelToLoad;
        currentLevel = Instantiate(levelToLoad, transform);
        currentLevel.transform.position = Vector2.zero;
        currentLevel.Prepare(rocket, screenArrow);
    }

    public void BeginCurrentLevel()
    {
        if (!currentLevel)
        {
            Debug.LogError($"Can't begin current level because it is null", this);
            return;
        }
        currentLevel.levelCompleted += OnCurrentLevelCompleted;
        currentLevel.Begin();
    }

    private void UnloadLevel(LevelController levelToUnload)
    {
        if (!levelToUnload) return;
        Destroy(levelToUnload.gameObject);
    }

    private void UnloadCurrentLevel()
    {
        UnloadLevel(currentLevel);
        currentLevelPrefab = null;
    }

    private void OnCurrentLevelCompleted(LevelController completedLevel)
    {
        Debug.Log($"LEVEL COMPLETED. LOADING NEXT LEVEL", this);
        completedLevel.levelCompleted -= OnCurrentLevelCompleted;
        LoadNextLevel();
    }

}
