using Sirenix.OdinInspector;
using UltEvents;
using UnityEngine;
using UnityEngine.Assertions;

public class LevelController : MonoBehaviour
{
    public CompletionController completionController;
    public TargetProvider targetProvider;
    public Rocket rocket;
    public Transform? initialRocketPosition;

    public UltEvent<LevelController> levelCompleted = new();

    private bool _levelBegan = false;


    System.Diagnostics.Stopwatch stopwatch = new System.Diagnostics.Stopwatch();

    public void Prepare(Rocket rocket, ScreenArrow screenArrow)
    {
        Assert.IsNotNull(rocket);
        Assert.IsNotNull(screenArrow);
        this.rocket = rocket;
        screenArrow.targetProvider = targetProvider;
        rocket.ResetLife();
        rocket.ResetPhysics();
        rocket.transform.SetPositionAndRotation(initialRocketPosition.position, initialRocketPosition.rotation);
        rocket.acceptsInputs = false;
    }

    private void Awake()
    {
        Assert.IsNotNull(targetProvider);
        Assert.IsNotNull(initialRocketPosition);
        completionController.completed += OnLevelCompleted;
    }

    [Button]
    public void Begin()
    {
        if (_levelBegan) return;
        _levelBegan = true;
        rocket.acceptsInputs = true;
        Debug.Log($"Level began!", this);
        stopwatch.Restart();
    }

    public void OnLevelCompleted()
    {
        stopwatch.Stop();
        Debug.Log($"Level completed! Time to complete: {stopwatch.Elapsed}", this);
        completionController.completed -= OnLevelCompleted;
        levelCompleted.Invoke(this);
    }
}
