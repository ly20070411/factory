using UnityEngine;
#if UNITY_EDITOR
using UnityEditor;
#endif

[CreateAssetMenu(fileName = "配方_", menuName = "炼丹/配方数据")]
public class 配方数据 : ScriptableObject
{
    public enum 稀有度等级
    {
        蓝,
        紫,
        橙
    }

    [System.Serializable]
    public class 药材条目
    {
        public 药材数据 药材;
        public int 数量 = 1;
    }

    [System.Serializable]
    public class 卦象条目
    {
        public string 卦名;
        public int 数量 = 1;
    }

    [Header("基本信息")]
    public string 配方名称;
    public string 丹药名称;
    public Sprite 配方图标;

    [Tooltip("成品丹药的图标（用于列表展示）")]
    public Sprite 丹药图标;

    [Header("炼制与价值")]
    [Tooltip("炼制该丹药所需时间（秒）")]
    [SerializeField] private float _炼制时间 = 0f;

    [Tooltip("丹药的基础价值（用于出售/定价）")]
    [SerializeField] private int _基础价值 = 0;

    public float 炼制时间 => _炼制时间;
    public int 基础价值 => _基础价值;

    [Header("稀有度与解锁")]

    [Tooltip("配方稀有度（蓝 / 紫 / 橙）")]
    [SerializeField] private 稀有度等级 _稀有度 = 稀有度等级.蓝;

    [Tooltip("解锁该配方所需的经验值")]
    [SerializeField] private int _解锁经验 = 0;

    [Tooltip("是否已解锁（存于配方资产本身，作为解锁状态来源）")]
    [SerializeField] private bool _是否解锁 = false;

    public 稀有度等级 稀有度 => _稀有度;
    public int 解锁经验 => _解锁经验;

    /// <summary>
    /// 是否已解锁（来源为配方资产本身）
    /// </summary>
    public bool 是否已解锁 => _是否解锁;

    [Header("所需药材（可拖入药材数据并设置数量）")]
    public 药材条目[] 所需药材;

    [Header("所需卦象（输入卦名并设置数量）")]
    public 卦象条目[] 所需卦象;

    [Header("五行目标值（需求）")]
    public int 目标木 = 0;
    public int 目标火 = 0;
    public int 目标土 = 0;
    public int 目标水 = 0;
    public int 目标金 = 0;

    public void 设置稀有度(稀有度等级 等级)
    {
        _稀有度 = 等级;
        标记已修改();
    }

    public void 设置解锁经验(int 经验)
    {
        _解锁经验 = Mathf.Max(0, 经验);
        标记已修改();
    }

    /// <summary>
    /// 设置炼制时间（秒），下限 0。
    /// </summary>
    public void 设置炼制时间(float 秒)
    {
        _炼制时间 = Mathf.Max(0f, 秒);
        标记已修改();
    }

    /// <summary>
    /// 设置基础价值，下限 0。
    /// </summary>
    public void 设置基础价值(int 价值)
    {
        _基础价值 = Mathf.Max(0, 价值);
        标记已修改();
    }

    /// <summary>
    /// 设置解锁状态并回写资产（编辑器下持久化到 .asset 文件）。
    /// </summary>
    public void 设置解锁(bool 解锁)
    {
        _是否解锁 = 解锁;
        标记已修改();
    }

    public string 获取显示名称()
    {
        return string.IsNullOrEmpty(丹药名称) ? 配方名称 : 丹药名称;
    }

    public Sprite 获取显示图标()
    {
        return 丹药图标 != null ? 丹药图标 : 配方图标;
    }

    public Color 获取稀有度颜色()
    {
        switch (_稀有度)
        {
            case 稀有度等级.紫:
                return new Color(0.55f, 0.25f, 1f);
            case 稀有度等级.橙:
                return new Color(1f, 0.55f, 0f);
            case 稀有度等级.蓝:
            default:
                return new Color(0.25f, 0.55f, 1f);
        }
    }

    public bool 资源是否充足()
    {
        if (所需卦象 != null && 所需卦象.Length > 0)
        {
            foreach (var 条目 in 所需卦象)
            {
                if (string.IsNullOrEmpty(条目.卦名)) continue;
                int 库存 = 仓储链表管理器.实例?.获取数量(条目.卦名, "卦象") ?? 0;
                if (库存 < 条目.数量)
                {
                    Debug.LogWarning($"卦象 {条目.卦名} 库存不足（需要 {条目.数量}，当前 {库存}）");
                    return false;
                }
            }
        }

        if (所需药材 != null && 所需药材.Length > 0)
        {
            foreach (var 条目 in 所需药材)
            {
                if (条目.药材 == null) continue;
                int 库存 = 仓储链表管理器.实例?.获取数量(条目.药材.药材名称, "药材") ?? 0;
                if (库存 < 条目.数量)
                {
                    Debug.LogWarning($"药材 {条目.药材.药材名称} 库存不足（需要 {条目.数量}，当前 {库存}）");
                    return false;
                }
            }
        }

        return true;
    }

    public bool 配方是否可用()
    {
        return _是否解锁 && 资源是否充足();
    }

    /// <summary>
    /// 编辑器下标记资产已修改并保存到磁盘。
    /// </summary>
    private void 标记已修改()
    {
#if UNITY_EDITOR
        EditorUtility.SetDirty(this);
        AssetDatabase.SaveAssets();
#endif
    }

    [System.Obsolete("请使用 资源是否充足 方法检查仓库库存")]
    public bool 所需卦象是否全部解锁()
    {
        Debug.LogWarning("所需卦象是否全部解锁已废弃，请改用 资源是否充足");
        return false;
    }

    [System.Obsolete("请使用 资源是否充足 方法检查仓库库存")]
    public bool 药材库存是否充足()
    {
        Debug.LogWarning("药材库存是否充足已废弃，请改用 资源是否充足");
        return false;
    }
}