using UnityEngine;
using System.Collections.Generic;

public class 等级系统 : MonoBehaviour
{
    [System.Serializable]
    public class 解锁条目
    {
        public string 物品名称;
        public string 物品类型; // 如 "配方"、"药材"、"金属"、"卦象"
    }

    [System.Serializable]
    public class 每级数据
    {
        public int 最大经验 = 100;
        public int 香火钱 = 0;
        public List<解锁条目> 解锁物品 = new List<解锁条目>();
    }

    [Header("等级配置（10级，索引0对应1级）")]
    public 每级数据[] 等级配置 = new 每级数据[10];

    [Header("当前状态")]
    [SerializeField] private int _当前等级 = 1;
    [SerializeField] private int _当前经验 = 0;

    public int 当前等级 => _当前等级;
    public int 当前经验 => _当前经验;
    public int 当前最大经验 => 等级配置[_当前等级 - 1].最大经验;
    public int 每日香火钱 => 等级配置[_当前等级 - 1].香火钱;

    void Start()
    {
        if (等级配置.Length != 10)
            Debug.LogError("等级配置数组长度必须为10！");

        // ★ 游戏启动时，根据当前等级解锁对应物品（例如从存档恢复后）
        初始化当前等级物品();
    }

    /// <summary>
    /// 根据当前等级解锁对应物品（用于游戏启动或存档加载后调用）
    /// </summary>
    public void 初始化当前等级物品()
    {
        var 仓库 = 仓储链表管理器.实例;
        if (仓库 == null)
        {
            Debug.LogError("仓储链表管理器未初始化，无法解锁物品！");
            return;
        }

        var 数据 = 等级配置[_当前等级 - 1];
        if (数据.解锁物品 == null || 数据.解锁物品.Count == 0)
            return;

        var 所有条目 = 仓库.获取所有物品();
        bool 有修改 = false;

        foreach (var 条目 in 数据.解锁物品)
        {
            if (string.IsNullOrEmpty(条目.物品名称) || string.IsNullOrEmpty(条目.物品类型))
                continue;

            foreach (var 物品 in 所有条目)
            {
                if (物品.名称 == 条目.物品名称 && 物品.类型 == 条目.物品类型 && !物品.是否解锁)
                {
                    物品.是否解锁 = true;
                    有修改 = true;
                    Debug.Log($"初始化解锁：{条目.物品名称} ({条目.物品类型})");
                    break;
                }
            }
        }

        if (有修改)
        {
            仓库.保存库存();
            Debug.Log($"已完成当前等级（{_当前等级}级）物品初始化解锁");
        }
    }

    public void 增加经验(int 经验值)
    {
        if (经验值 <= 0 || _当前等级 >= 10) return;
        _当前经验 += 经验值;
        while (_当前等级 < 10 && _当前经验 >= 等级配置[_当前等级 - 1].最大经验)
        {
            _当前经验 -= 等级配置[_当前等级 - 1].最大经验;
            升级();
        }
    }

    private void 升级()
    {
        if (_当前等级 >= 10) return;
        int 新等级 = _当前等级 + 1;
        var 数据 = 等级配置[新等级 - 1];

        var 仓库 = 仓储链表管理器.实例;
        if (仓库 == null)
        {
            Debug.LogError("仓储链表管理器未初始化！");
            return;
        }

        var 所有条目 = 仓库.获取所有物品();
        bool 有修改 = false;

        foreach (var 条目 in 数据.解锁物品)
        {
            if (string.IsNullOrEmpty(条目.物品名称) || string.IsNullOrEmpty(条目.物品类型)) continue;
            foreach (var 物品 in 所有条目)
            {
                if (物品.名称 == 条目.物品名称 && 物品.类型 == 条目.物品类型 && !物品.是否解锁)
                {
                    物品.是否解锁 = true;
                    有修改 = true;
                    Debug.Log($"升级解锁：{条目.物品名称} ({条目.物品类型})");
                    break;
                }
            }
        }

        if (有修改) 仓库.保存库存();

        _当前等级 = 新等级;
        Debug.Log($"升级至 {_当前等级} 级，每日香火钱变为 {每日香火钱}");
    }

    public void 设置等级(int 等级, int 经验)
    {
        _当前等级 = Mathf.Clamp(等级, 1, 10);
        _当前经验 = 经验;
        // 设置后立即初始化该等级的物品解锁
        初始化当前等级物品();
    }

    public float 获取进度()
    {
        if (_当前等级 >= 10) return 1f;
        int 上限 = 等级配置[_当前等级 - 1].最大经验;
        return 上限 == 0 ? 0 : (float)_当前经验 / 上限;
    }
}