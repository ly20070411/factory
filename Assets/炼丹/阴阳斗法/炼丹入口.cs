using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

/// <summary>挂在主界面的「炼丹」按钮上，点击后进入炼丹斗法场景。</summary>
[RequireComponent(typeof(Button))]
public class 炼丹入口 : MonoBehaviour
{
    [Tooltip("要进入的场景资源路径，需在 Build Settings 中")]
    public string 目标场景路径 = "Assets/Scenes/炼丹.unity";

    void Start()
    {
        Button 按钮 = GetComponent<Button>();
        if (按钮 != null) 按钮.onClick.AddListener(进入炼丹);
    }

    public void 进入炼丹()
    {
        int 索引 = SceneUtility.GetBuildIndexByScenePath(目标场景路径);

        if (索引 < 0)
        {
            Debug.LogError("炼丹场景未加入 Build Settings：" + 目标场景路径);
            return;
        }

        SceneManager.LoadScene(索引);
    }
}
