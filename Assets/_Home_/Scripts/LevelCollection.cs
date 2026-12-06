using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "LevelCollection", menuName = "Scriptable Objects/LevelCollection")]
public class LevelCollection : ScriptableObject
{
  public List<LevelController> levels = new();

  public void EnsureValidLevels()
  {
    for (int i = levels.Count - 1; i >= 0; i--)
    {
      if (levels[i]) continue;

      levels.RemoveAt(i);
      Debug.LogError($"Null elements found at Level Collection {name}", this);
    }
  }
  public LevelController GetFirstLevel()
  {
    if (!IsCollectionValid()) return null;
    return levels[0];
  }

  /// <summary>
  /// Returns the next level after the given one. If the given one is null, the first level is returned.
  /// </summary>
  /// <param name="previousLevel"></param>
  /// <returns>LevelController after given one, first if null parameter, null if parameter is last.</returns>
  public LevelController GetLevelAfter(LevelController previousLevel)
  {
    if (previousLevel == null) return GetFirstLevel();
    if (!IsCollectionValid()) return null;
    int previousLevelIndex = levels.IndexOf(previousLevel);
    if (previousLevelIndex == -1) return null;
    int nextLevelIndex = previousLevelIndex + 1;
    if (nextLevelIndex >= levels.Count) return null;
    return levels[nextLevelIndex];
  }

  private bool IsCollectionValid()
  {
    if (levels == null || levels.Count <= 0) return false;
    return true;
  }
}
