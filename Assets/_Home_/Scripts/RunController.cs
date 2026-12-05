using System.Threading.Tasks;
using Cysharp.Threading.Tasks;
using Sirenix.OdinInspector;
using Sirenix.OdinInspector.Editor.Validation;
using Unity.Loading;
using UnityEngine;

public class RunController : MonoBehaviour
{
    public Rocket rocket;
    public ScreenArrow screenArrow;

    [SerializeField]
    private LevelController currentLevel;
    public LevelController levelToLoad;

    [Button]
    public void LoadLevel()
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
