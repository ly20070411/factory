#if UNITY_EDITOR
using System.Collections.Generic;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// 主界面重构：删掉调制/寻访/布局/旧炼丹页面，重建仓库与市场，接入页面管理器。
/// 菜单：工具/基础框架/重构主界面
/// </summary>
public static class 主界面重构器
{
    public const string 主场景路径 = "Assets/using UnityEngine;.unity";
    public const string 药材目录 = "Assets/炼丹/药材/阴阳";

    static Font 字体;

    [MenuItem("工具/基础框架/重构主界面")]
    public static void 重构()
    {
        字体 = AssetDatabase.LoadAssetAtPath<Font>("Assets/字体/DENG.TTF");
        if (字体 == null) 字体 = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");

        确保文件夹("Assets/炼丹/药材");
        确保文件夹(药材目录);

        药材数据[] 药材 = 建药材资产();

        var 场景 = EditorSceneManager.OpenScene(主场景路径, OpenSceneMode.Single);
        GameObject 画布物 = GameObject.Find("Canvas");
        if (画布物 == null)
        {
            Debug.LogError("主场景未找到 Canvas");
            return;
        }

        Transform 画布 = 画布物.transform;

        // 1. 删除停用系统的顶栏按钮
        删除(画布, "调制");
        删除(画布, "寻访");
        删除(画布, "布局");

        // 2. 删除停用系统的页面
        删除(画布, "调制面板");
        删除(画布, "寻访页面");
        删除(画布, "布局页面");
        删除(画布, "炼丹页面");
        删除(画布, "选择配方页面");

        // 3. 全局背景 + 菜单页
        if (画布.Find("背景") == null) 满屏(画布, "背景", new Color(0.035f, 0.04f, 0.055f, 1f));

        Transform 菜单页 = 画布.Find("菜单页面");
        if (菜单页 == null)
        {
            菜单页 = 全屏容器(画布, "菜单页面");
            UIPage 菜单组件 = 菜单页.gameObject.AddComponent<UIPage>();
            菜单组件.页面名 = "菜单页面";
        }

        string[] 导航 = { "仓库", "市场", "炼丹" };
        for (int i = 0; i < 导航.Length; i++)
        {
            string 名 = 导航[i];
            Transform 钮 = 画布.Find(名);
            if (钮 == null) 钮 = 菜单页.Find(名);
            if (钮 != null) 钮.SetParent(菜单页, false);

            Vector2 位 = i == 0 ? new Vector2(-380f, -260f) : (i == 1 ? new Vector2(0f, -260f) : new Vector2(380f, -260f));
            摆按钮(菜单页, 名, 位);
            美化按钮(菜单页, 名);
        }

        // 迁移旧版直接挂在 Canvas 上的标题（避免重复）
        删除(画布, "主标题");
        删除(画布, "副标题");

        if (菜单页.Find("主标题") == null)
        {
            文字(菜单页, "主标题", "狸奴丹坊", 76, new Color(0.93f, 0.80f, 0.50f), TextAnchor.MiddleCenter,
                字体, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0f, 150f), new Vector2(900f, 110f));
            文字(菜单页, "副标题", "炼丹 · 药材 · 仓库 · 订单", 26, new Color(0.55f, 0.58f, 0.68f), TextAnchor.MiddleCenter,
                字体, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0f, 70f), new Vector2(900f, 40f));
        }

        // 页面管理器（默认页面 = 菜单页）
        if (画布物.GetComponent<页面管理器>() == null) 画布物.AddComponent<页面管理器>();
        页面管理器 管理器 = 画布物.GetComponent<页面管理器>();
        管理器.默认页面 = 菜单页.GetComponent<UIPage>();

        菜单页.SetSiblingIndex(1); // 背景之后、内容页面之前

        // 4. 重建仓库页
        重建仓库(画布);

        // 5. 重建市场页
        重建市场(画布, 药材);

        // 页面默认关闭
        Transform 仓库页 = 画布.Find("仓库页面");
        Transform 市场页 = 画布.Find("市场页面");
        if (仓库页 != null) 仓库页.gameObject.SetActive(false);
        if (市场页 != null) 市场页.gameObject.SetActive(false);

        EditorSceneManager.MarkSceneDirty(场景);
        EditorSceneManager.SaveScene(场景);
        AssetDatabase.SaveAssets();

        Debug.Log("主界面已重构：仓库/市场重建，调制/寻访/布局/旧炼丹已移除。");
    }

    static void 删除(Transform 父, string 名)
    {
        Transform 子 = 父.Find(名);
        if (子 != null) Object.DestroyImmediate(子.gameObject);
    }

    static void 清空子物体(Transform 父, params string[] 保留)
    {
        for (int i = 父.childCount - 1; i >= 0; i--)
        {
            Transform 子 = 父.GetChild(i);
            bool 留 = false;
            for (int k = 0; k < 保留.Length; k++)
            {
                if (子.name == 保留[k]) { 留 = true; break; }
            }
            if (!留) Object.DestroyImmediate(子.gameObject);
        }
    }

    static void 重建仓库(Transform 画布)
    {
        Transform 页 = 画布.Find("仓库页面");
        if (页 == null)
        {
            Debug.LogWarning("未找到仓库页面");
            return;
        }

        清空子物体(页, "关闭");
        铺满(页);
        页.SetAsLastSibling();
        满屏(页, "背景", new Color(0.045f, 0.05f, 0.07f, 1f));

        文字(页, "标题", "仓 库", 40, new Color(0.93f, 0.80f, 0.50f), TextAnchor.MiddleLeft,
            字体, new Vector2(0f, 1f), new Vector2(0f, 1f), new Vector2(80f, -36f), new Vector2(400f, 56f));

        Text 汇总 = 文字(页, "汇总", "", 22, new Color(0.66f, 0.69f, 0.78f), TextAnchor.MiddleLeft,
            字体, new Vector2(0f, 1f), new Vector2(0f, 1f), new Vector2(80f, -98f), new Vector2(1200f, 30f));

        RectTransform 内容 = 矩形(页, "内容区", new Vector2(0f, 1f), new Vector2(0f, 1f),
            new Vector2(80f, -190f), new Vector2(1500f, 720f));

        仓库面板 面板 = 页.gameObject.GetComponent<仓库面板>();
        if (面板 == null) 面板 = 页.gameObject.AddComponent<仓库面板>();
        面板.内容区 = 内容;
        面板.汇总文本 = 汇总;
        面板.字体 = 字体;
    }

    static void 重建市场(Transform 画布, 药材数据[] 药材)
    {
        Transform 页 = 画布.Find("市场页面");
        if (页 == null)
        {
            Debug.LogWarning("未找到市场页面");
            return;
        }

        清空子物体(页, "关闭");
        铺满(页);
        页.SetAsLastSibling();
        满屏(页, "背景", new Color(0.045f, 0.05f, 0.07f, 1f));

        // ---------------- 药材区 ----------------
        RectTransform 列表 = 矩形(页, "药材列表", new Vector2(0f, 1f), new Vector2(0f, 1f),
            new Vector2(80f, -150f), new Vector2(700f, 760f));

        Image 详情 = 面板(页, "详情", new Vector2(0f, 1f), new Vector2(0f, 1f),
            new Vector2(840f, -150f), new Vector2(480f, 460f), new Color(0.07f, 0.08f, 0.115f, 0.94f));

        Transform 详情根 = 详情.transform;
        Text 名称 = 文字(详情根, "名称", "—", 30, new Color(0.93f, 0.86f, 0.72f), TextAnchor.MiddleLeft,
            字体, new Vector2(0f, 1f), new Vector2(0f, 1f), new Vector2(24f, -20f), new Vector2(380f, 40f));
        Text 单价 = 文字(详情根, "单价", "单价：-", 22, new Color(0.80f, 0.83f, 0.90f), TextAnchor.MiddleLeft,
            字体, new Vector2(0f, 1f), new Vector2(0f, 1f), new Vector2(24f, -76f), new Vector2(380f, 30f));
        Text 库存 = 文字(详情根, "库存", "库存：-", 22, new Color(0.80f, 0.83f, 0.90f), TextAnchor.MiddleLeft,
            字体, new Vector2(0f, 1f), new Vector2(0f, 1f), new Vector2(24f, -116f), new Vector2(380f, 30f));
        Text 数量 = 文字(详情根, "数量", "数量：1", 22, new Color(0.80f, 0.83f, 0.90f), TextAnchor.MiddleLeft,
            字体, new Vector2(0f, 1f), new Vector2(0f, 1f), new Vector2(24f, -156f), new Vector2(380f, 30f));
        Text 合计 = 文字(详情根, "合计", "合计：0", 22, new Color(0.93f, 0.80f, 0.50f), TextAnchor.MiddleLeft,
            字体, new Vector2(0f, 1f), new Vector2(0f, 1f), new Vector2(24f, -196f), new Vector2(380f, 30f));
        Text 提示 = 文字(详情根, "提示", "", 20, new Color(0.88f, 0.62f, 0.45f), TextAnchor.MiddleLeft,
            字体, new Vector2(0f, 1f), new Vector2(0f, 1f), new Vector2(24f, -360f), new Vector2(430f, 30f));

        Button 减 = 按钮(详情根, "减", "-", new Vector2(0f, 1f), new Vector2(0f, 1f),
            new Vector2(24f, -240f), new Vector2(60f, 48f), new Color(0.16f, 0.17f, 0.22f, 0.95f), 28);
        Button 加 = 按钮(详情根, "加", "+", new Vector2(0f, 1f), new Vector2(0f, 1f),
            new Vector2(96f, -240f), new Vector2(60f, 48f), new Color(0.16f, 0.17f, 0.22f, 0.95f), 28);
        Button 购买 = 按钮(详情根, "购买", "购买", new Vector2(0f, 1f), new Vector2(0f, 1f),
            new Vector2(24f, -300f), new Vector2(200f, 48f), new Color(0.30f, 0.23f, 0.10f, 1f), 24);

        市场面板 面板组件 = 页.gameObject.GetComponent<市场面板>();
        if (面板组件 == null) 面板组件 = 页.gameObject.AddComponent<市场面板>();
        面板组件.药材列表 = 药材;
        面板组件.列表区 = 列表;
        面板组件.字体 = 字体;
        面板组件.名称文本 = 名称;
        面板组件.单价文本 = 单价;
        面板组件.库存文本 = 库存;
        面板组件.数量文本 = 数量;
        面板组件.总价文本 = 合计;
        面板组件.提示文本 = 提示;
        面板组件.购买按钮 = 购买;
        面板组件.加号按钮 = 加;
        面板组件.减号按钮 = 减;

        // ---------------- 订单区 ----------------
        RectTransform 订单页 = 矩形(页, "订单页", new Vector2(0f, 1f), new Vector2(0f, 1f),
            new Vector2(0f, -100f), new Vector2(1920f, 980f));

        Image 订单底 = 订单页.gameObject.AddComponent<Image>();
        订单底.color = new Color(0.045f, 0.05f, 0.07f, 1f);
        订单底.raycastTarget = false;

        Text 日期 = 文字(订单页, "日期", "", 26, new Color(0.93f, 0.86f, 0.68f), TextAnchor.MiddleLeft,
            字体, new Vector2(0f, 1f), new Vector2(0f, 1f), new Vector2(80f, -24f), new Vector2(900f, 36f));

        RectTransform 订单列表 = 矩形(订单页, "订单列表", new Vector2(0f, 1f), new Vector2(0f, 1f),
            new Vector2(80f, -80f), new Vector2(1600f, 620f));

        Text 订单提示 = 文字(订单页, "订单提示", "", 20, new Color(0.88f, 0.72f, 0.50f), TextAnchor.MiddleLeft,
            字体, new Vector2(0f, 1f), new Vector2(0f, 1f), new Vector2(80f, -720f), new Vector2(1200f, 30f));

        Button 下一天 = 按钮(订单页, "下一天", "下一天", new Vector2(1f, 1f), new Vector2(1f, 1f),
            new Vector2(-120f, -20f), new Vector2(200f, 52f), new Color(0.30f, 0.23f, 0.10f, 1f), 24);

        订单面板 面板订单 = 订单页.gameObject.AddComponent<订单面板>();
        面板订单.列表区 = 订单列表;
        面板订单.日期文本 = 日期;
        面板订单.提示文本 = 订单提示;
        面板订单.下一天按钮 = 下一天;
        面板订单.字体 = 字体;

        订单页.gameObject.SetActive(false);

        // ---------------- 顶栏 ----------------
        文字(页, "标题", "市 场", 40, new Color(0.93f, 0.80f, 0.50f), TextAnchor.MiddleLeft,
            字体, new Vector2(0f, 1f), new Vector2(0f, 1f), new Vector2(80f, -36f), new Vector2(320f, 56f));

        Text 钱顶 = 文字(页, "钱", "钱：0", 28, new Color(0.95f, 0.86f, 0.60f), TextAnchor.MiddleLeft,
            字体, new Vector2(0f, 1f), new Vector2(0f, 1f), new Vector2(400f, -46f), new Vector2(300f, 40f));

        Button 药材页签 = 按钮(页, "页签_药材", "药材", new Vector2(0f, 1f), new Vector2(0f, 1f),
            new Vector2(700f, -40f), new Vector2(140f, 46f), new Color(0.30f, 0.23f, 0.10f, 1f), 22);
        Button 订单页签 = 按钮(页, "页签_订单", "订单", new Vector2(0f, 1f), new Vector2(0f, 1f),
            new Vector2(850f, -40f), new Vector2(140f, 46f), new Color(0.14f, 0.15f, 0.20f, 1f), 22);

        面板组件.页签_药材 = 药材页签;
        面板组件.页签_订单 = 订单页签;
        面板组件.订单页 = 订单页.gameObject;

        Transform 关闭按钮 = 页.Find("关闭");
        if (关闭按钮 != null) 关闭按钮.SetAsLastSibling();

        面板组件.钱文本 = 钱顶;
    }

    static 药材数据[] 建药材资产()
    {
        string[] 名 = { "朱砂", "青黛", "雄黄", "寒水石", "紫石英", "云母" };
        int[] 价 = { 20, 22, 25, 28, 32, 36 };
        五行类型[] 行 = { 五行类型.火, 五行类型.木, 五行类型.土, 五行类型.水, 五行类型.金, 五行类型.土 };

        List<药材数据> 列表 = new List<药材数据>();
        for (int i = 0; i < 名.Length; i++)
        {
            string 路径 = 药材目录 + "/" + 名[i] + ".asset";
            药材数据 资产 = AssetDatabase.LoadAssetAtPath<药材数据>(路径);
            if (资产 != null)
            {
                列表.Add(资产); // 已有药材保留编辑结果（图标/价格）
                continue;
            }

            资产 = ScriptableObject.CreateInstance<药材数据>();
            AssetDatabase.CreateAsset(资产, 路径);

            资产.药材名称 = 名[i];
            资产.基础价格 = 价[i];
            资产.五行属性 = 行[i];
            资产.木 = 0; 资产.火 = 0; 资产.土 = 0; 资产.水 = 0; 资产.金 = 0;
            EditorUtility.SetDirty(资产);
            列表.Add(资产);
        }

        return 列表.ToArray();
    }

    // ---------------------------------------------------------------- 组件

    static void 铺满(Transform 页)
    {
        RectTransform 框 = 页 as RectTransform;
        if (框 == null) return;
        框.anchorMin = Vector2.zero;
        框.anchorMax = Vector2.one;
        框.offsetMin = Vector2.zero;
        框.offsetMax = Vector2.zero;
    }

    static void 摆按钮(Transform 画布, string 名, Vector2 位)
    {
        Transform 钮 = 画布.Find(名);
        if (钮 == null) return;
        RectTransform 框 = 钮 as RectTransform;
        if (框 == null) return;
        框.anchorMin = new Vector2(0.5f, 0.5f);
        框.anchorMax = new Vector2(0.5f, 0.5f);
        框.pivot = new Vector2(0.5f, 0.5f);
        框.anchoredPosition = 位;
    }

    static void 美化按钮(Transform 画布, string 名)
    {
        Transform 钮 = 画布.Find(名);
        if (钮 == null) return;

        Image 图 = 钮.GetComponent<Image>();
        if (图 != null) 图.color = new Color(0.12f, 0.13f, 0.18f, 0.96f);

        Text 字 = 钮.GetComponentInChildren<Text>(true);
        if (字 != null) 字.color = new Color(0.92f, 0.86f, 0.70f, 1f);

        TMPro.TMP_Text 文 = 钮.GetComponentInChildren<TMPro.TMP_Text>(true);
        if (文 != null) 文.color = new Color(0.92f, 0.86f, 0.70f, 1f);
    }

    static RectTransform 全屏容器(Transform 父, string 名)
    {
        GameObject 物 = new GameObject(名, typeof(RectTransform));
        物.transform.SetParent(父, false);

        RectTransform 框 = 物.GetComponent<RectTransform>();
        框.anchorMin = Vector2.zero;
        框.anchorMax = Vector2.one;
        框.offsetMin = Vector2.zero;
        框.offsetMax = Vector2.zero;
        return 框;
    }

    static Image 满屏(Transform 父, string 名, Color 色)
    {
        GameObject 物 = new GameObject(名, typeof(RectTransform), typeof(Image));
        物.transform.SetParent(父, false);
        物.transform.SetAsFirstSibling();

        RectTransform 框 = 物.GetComponent<RectTransform>();
        框.anchorMin = Vector2.zero;
        框.anchorMax = Vector2.one;
        框.offsetMin = Vector2.zero;
        框.offsetMax = Vector2.zero;

        Image 图 = 物.GetComponent<Image>();
        图.color = 色;
        图.raycastTarget = false;
        return 图;
    }

    static RectTransform 矩形(Transform 父, string 名, Vector2 锚, Vector2 轴, Vector2 位, Vector2 尺)
    {
        GameObject 物 = new GameObject(名, typeof(RectTransform));
        物.transform.SetParent(父, false);

        RectTransform 框 = 物.GetComponent<RectTransform>();
        框.anchorMin = 锚;
        框.anchorMax = 锚;
        框.pivot = 轴;
        框.anchoredPosition = 位;
        框.sizeDelta = 尺;
        return 框;
    }

    static Text 文字(Transform 父, string 名, string 内容, int 字号, Color 色, TextAnchor 对齐,
        Font 字体, Vector2 锚, Vector2 轴, Vector2 位, Vector2 尺)
    {
        RectTransform 框 = 矩形(父, 名, 锚, 轴, 位, 尺);
        Text 文 = 框.gameObject.AddComponent<Text>();
        文.font = 字体;
        文.text = 内容;
        文.fontSize = 字号;
        文.color = 色;
        文.alignment = 对齐;
        文.horizontalOverflow = HorizontalWrapMode.Overflow;
        文.verticalOverflow = VerticalWrapMode.Overflow;
        文.raycastTarget = false;
        return 文;
    }

    static Image 面板(Transform 父, string 名, Vector2 锚, Vector2 轴, Vector2 位, Vector2 尺, Color 色)
    {
        RectTransform 框 = 矩形(父, 名, 锚, 轴, 位, 尺);
        Image 图 = 框.gameObject.AddComponent<Image>();
        图.color = 色;
        图.raycastTarget = false;

        Outline 边 = 框.gameObject.AddComponent<Outline>();
        边.effectColor = new Color(0.72f, 0.60f, 0.34f, 0.28f);
        边.effectDistance = new Vector2(1f, -1f);
        return 图;
    }

    static Button 按钮(Transform 父, string 名, string 内容, Vector2 锚, Vector2 轴, Vector2 位,
        Vector2 尺, Color 底色, int 字号)
    {
        RectTransform 框 = 矩形(父, 名, 锚, 轴, 位, 尺);
        Image 图 = 框.gameObject.AddComponent<Image>();
        图.color = 底色;

        Button 钮 = 框.gameObject.AddComponent<Button>();
        钮.targetGraphic = 图;

        ColorBlock 色块 = 钮.colors;
        色块.normalColor = Color.white;
        色块.highlightedColor = new Color(1f, 0.95f, 0.82f, 1f);
        色块.pressedColor = new Color(0.85f, 0.80f, 0.70f, 1f);
        钮.colors = 色块;

        文字(框, "字", 内容, 字号, new Color(0.93f, 0.88f, 0.78f), TextAnchor.MiddleCenter,
            字体, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), Vector2.zero, 尺 - new Vector2(8f, 8f));

        return 钮;
    }

    static void 确保文件夹(string 路径)
    {
        if (AssetDatabase.IsValidFolder(路径)) return;
        string 父 = System.IO.Path.GetDirectoryName(路径).Replace('\\', '/');
        string 名 = System.IO.Path.GetFileName(路径);
        if (!AssetDatabase.IsValidFolder(父)) 确保文件夹(父);
        AssetDatabase.CreateFolder(父, 名);
    }
}
#endif
