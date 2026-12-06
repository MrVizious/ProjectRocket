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

    [SerializeField]
    private LevelController currentLevel;

    private void Awake()
    {
        Assert.IsNotNull(rocket);
        rocket.acceptsInputs = false;
    }
    [Button]
    public void BeginCurrentLevel()
    {
        if (!currentLevel) return;
        currentLevel.Begin();
    }
    [Button]
    public void LoadLevel(LevelController levelToLoad)
    {
        UnloadCurrentLevel();
        currentLevel = Instantiate(levelToLoad, transform);
        currentLevel.transform.position = Vector2.zero;
        currentLevel.Prepare(rocket, screenArrow);
    }

    [Button]
    public void UnloadCurrentLevel()
    {
        UnloadLevel(currentLevel);
    }

    public void UnloadLevel(LevelController levelToUnload)
    {
        if (!levelToUnload) return;
        Destroy(levelToUnload.gameObject);
    }

}
