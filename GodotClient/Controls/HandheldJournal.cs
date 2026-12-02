using System;
using System.Collections.Generic;
using System.Linq;
using Godot;
using Library;
using ZirconClient.Scripts;

namespace ZirconClient.Controls;

/// <summary>Handheld-only journal. Input ownership and gameplay transitions belong to GameScene.</summary>
public partial class HandheldJournal : Control
{
    private static readonly string[] Tabs = { "背包", "人物", "技能", "任务", "社交", "系统" };
    private static readonly string[][] Categories = {
        new[] { "全部", "装备", "消耗", "材料", "任务", "腰带" },
        new[] { "装备", "属性", "抗性", "称号", "坐骑" },
        new[] { "已学", "主动", "开关", "被动", "未学" },
        new[] { "全部", "进行中", "已完成" }, new[] { "好友", "组队", "行会", "邮件", "排行" },
        new[] { "显示", "音频", "操作", "游戏", "帮助", "离开" }
    };
    private static readonly Color Ink = new("101215"), Deep = new("16191e"), Tile = new("1c2027"),
        Selected = new("2d271a"), Paper = new("f5f0e1"), Muted = new("9ca3af"), Gold = new("e2bf68"), GoldBright = new("ffea9f"), Line = new("2c3138");
    private readonly GameScene game;
    private readonly List<JournalEntry> rows = new();
    private readonly List<Rect2I> cells = new(); // y includes page number; one rectangle per stable entry
    private readonly Dictionary<(string, int, int), Bookmark> memory = new();
    private sealed class Bookmark { public string Id; public int Index, Scroll; public bool Sorted; }
    private sealed class Menu { public string Title; public IReadOnlyList<JournalAction> Actions; public int Index; }
    private readonly Stack<Menu> menus = new();
    private readonly int[] categories = new int[6];
    private readonly Control sheet = new();
    private readonly ScrollContainer scroll = new();
    private readonly Label detail = new();
    private readonly PaperDoll doll = GameScene.CreateJournalPaperDoll();
    private Font font;
    private Bookmark mark;
    private int tab, index, pages, scrollCap;
    private string feedback = "";
    private double elapsed;
    private bool projectionDirty;
    private Texture2D questPreview;
    private string primaryHint, secondaryHint;
    public void InvalidateProjection() => projectionDirty = true;
    private int CardTop => Preview ? 142 : tab == 2 || questPreview != null ? 140 : 54;
    private int Cat => categories[tab];
    private bool BagGrid => tab == 0 && Cat != 5;
    private int Cols => tab switch { 0 => Cat == 5 ? 5 : Math.Max(6, rows.Count == 0 ? 1 : rows.Max(row => row.Width)), 1 when Cat == 0 => 2, 2 => 6, _ => 1 };
    private int Lines => BagGrid ? Math.Max(6, rows.Count == 0 ? 1 : rows.Max(row => row.Height)) : tab == 0 && Cat == 5 ? 2 : Cols == 1 ? 7 : 5;
    private int Page => rows.Count == 0 ? 0 : cells[index].Position.Y / Lines;
    private bool Preview => tab == 0 || (tab == 1 && Cat == 0);
    public bool IsOpen { get; private set; }
    public bool HasActionOverlay => menus.Count != 0;

    public HandheldJournal(GameScene game)
    {
        this.game = game;
        Name = "HandheldJournal";
        MouseFilter = MouseFilterEnum.Stop;
        SetAnchorsAndOffsetsPreset(LayoutPreset.FullRect);
        AddChild(sheet);
        sheet.Size = new(640, 360);
        sheet.MouseFilter = MouseFilterEnum.Ignore;
        sheet.Draw += DrawSheet;
        sheet.AddChild(doll);
        doll.Scale = Vector2.One * .40f;
        doll.Position = new(550, 95);
        sheet.AddChild(scroll);
        scroll.HorizontalScrollMode = ScrollContainer.ScrollMode.Disabled;
        scroll.VerticalScrollMode = ScrollContainer.ScrollMode.Auto;
        scroll.AddChild(detail);
        detail.SizeFlagsHorizontal = SizeFlags.ExpandFill;
        detail.AutowrapMode = TextServer.AutowrapMode.WordSmart;
        detail.VerticalAlignment = VerticalAlignment.Top;
        font = MirSkin.GetFont() ?? (Font)ThemeDB.FallbackFont;
        detail.AddThemeFontOverride("font", font);
        detail.AddThemeFontSizeOverride("font_size", 12);
        detail.AddThemeColorOverride("font_color", Paper);
        Resized += Fit;
        Visible = false;
        SetProcess(false);
    }
    private void Fit()
    {
        float scale = Math.Min(Size.X / 640, Size.Y / 360);
        sheet.Scale = Vector2.One * scale;
        sheet.Position = (Size - sheet.Size * scale) / 2;
        QueueRedraw();
    }
    public override void _Draw() => DrawRect(new Rect2(Vector2.Zero, Size), Deep);
    public void Open()
    {
        IsOpen = Visible = true;
        Fit(); Load(); SetProcess(true);
    }
    public void Close()
    {
        if (IsOpen) Save();
        menus.Clear(); feedback = ""; doll.Visible = false; doll.SetProcess(false);
        Visible = IsOpen = false; SetProcess(false);
    }
    public override void _Process(double delta)
    {
        if (!IsVisibleInTree()) return;
        if (projectionDirty) { Save(); Reload(); }
        elapsed += delta;
        if (elapsed < 1) return;
        elapsed = 0;
        sheet.QueueRedraw(); // Status is live. Requery the projection on page entry and before actions.
    }
    private void Save()
    {
        if (mark == null) return;
        mark.Id = rows.Count > 0 ? rows[index].Id : null;
        mark.Index = index; mark.Scroll = scroll.ScrollVertical;
    }
    private void Load()
    {
        var key = (game.StartInfo?.Name ?? "", tab, Cat);
        if (!memory.TryGetValue(key, out mark)) memory[key] = mark = new Bookmark();
        feedback = ""; Reload();
    }
    private void Reload()
    {
        projectionDirty = false;
        rows.Clear(); game.JournalEntries(tab, Cat, rows);
        if (mark.Sorted) rows.Sort(static (a,b) => {
            int order = StringComparer.CurrentCulture.Compare(a.Name, b.Name);
            return order != 0 ? order : StringComparer.Ordinal.Compare(a.Id, b.Id);
        });
        index = -1;
        for (int i = 0; i < rows.Count; i++) if (rows[i].Id == mark.Id) { index = i; break; }
        if (index < 0)
        {
            if (menus.Count > 0) { menus.Clear(); feedback = "项目已变更，操作已取消"; }
            index = Math.Clamp(mark.Index, 0, Math.Max(0, rows.Count - 1));
        }
        Pack(); Present();
    }
    private void Pack()
    {
        cells.Clear();
        int page = 0, cols = Cols, lines = Lines;
        var occupied = new bool[cols, lines];
        foreach (var row in rows)
        {
            int w = BagGrid ? Math.Max(1, row.Width) : 1;
            int h = BagGrid ? Math.Max(1, row.Height) : 1;
            // PC occupancy is preserved. Repack complete items at page breaks;
            // copying a continuous PC row index would cut a tall item in half.
            while (true)
            {
                for (int y = 0; y <= lines-h; y++) for (int x = 0; x <= cols-w; x++)
                {
                    bool free = true;
                    for (int dy = 0; dy < h && free; dy++)
                        for (int dx = 0; dx < w; dx++)
                            if (occupied[x+dx,y+dy]) { free = false; break; }
                    if (!free) continue;
                    for (int dy = 0; dy < h; dy++) for (int dx = 0; dx < w; dx++) occupied[x+dx,y+dy] = true;
                    cells.Add(new(x,y+page*lines,w,h)); goto placed;
                }
                page++;
                Array.Clear(occupied);
            }
            placed: ;
        }
        pages = page+1;
    }
    private JournalEntry Presentation(int i, bool detailRequested) => tab < 2
        ? game.JournalGearPresentation(tab, Cat, rows[i], detailRequested) : rows[i];
    private void Present()
    {
        bool modal = menus.Count > 0;
        doll.Visible = Preview && !modal; doll.SetProcess(doll.Visible);
        scroll.Visible = !modal;
        if (modal) { sheet.QueueRedraw(); return; }
        questPreview = tab == 3 && rows.Count != 0 ? game.JournalQuestPreview(rows[index].Id) : null;
        primaryHint = secondaryHint = null;
        if (rows.Count > 0)
        {
            var id = rows[index].Id;
            primaryHint = (tab == 1 && Cat == 0) || (tab == 0 && id.StartsWith("equipped:", StringComparison.Ordinal)) ? "更换装备" : ActionHint(game.JournalActions(tab, Cat, id, false), "操作");
            secondaryHint = ActionHint(game.JournalActions(tab, Cat, id, true), tab == 0 && Cat != 5 ? "绑定腰带" : "更多操作");
        }
        int y = CardTop + 24;
        scroll.Position = new(334,y); scroll.Size = new(290,314-y);
        doll.Scale = Vector2.One * (tab == 1 ? .48f : .40f);
        doll.Position = new(550, 95);
        string text = rows.Count == 0 ? "此分类暂无记录。" : Presentation(index, true).Detail ?? "";
        if (detail.Text != text) detail.Text = text;
        scrollCap = mark.Scroll;
        Callable.From(RestoreScroll).CallDeferred();
        sheet.QueueRedraw();
    }
    private void RestoreScroll() { if (IsOpen) scroll.ScrollVertical = scrollCap; }
    public void SelectTab(int selected)
    {
        if (!IsOpen || (uint)selected >= (uint)Tabs.Length) return;
        Save();
        menus.Clear();
        tab = selected;
        Load();
    }

    public void ScrollDetail(int direction)
    {
        if (!IsOpen || menus.Count != 0) return;
        scroll.ScrollVertical += Math.Sign(direction)*30;
        scrollCap = mark.Scroll = scroll.ScrollVertical;
    }
    public bool Back()
    {
        if (menus.Count == 0) return false;
        menus.Pop(); Present(); return true;
    }
    public void Command(Key key)
    {
        if (!IsOpen) return;
        if (menus.TryPeek(out var menu))
        {
            if (key == Key.Up || key == Key.Down) menu.Index = Math.Clamp(menu.Index + (key == Key.Up ? -1 : 1), 0, menu.Actions.Count-1);
            if (key == Key.Enter)
            {
                Save(); Reload(); if (menus.Count == 0) return;
                var action = menu.Actions[menu.Index];
                if (action.DisabledReason != null) { feedback = action.DisabledReason; sheet.QueueRedraw(); return; }
                if (action.Children != null) Push(action.Label, action.Children());
                else if (action.Execute != null) { menus.Clear(); feedback = action.Execute() ?? ""; if (IsOpen) Reload(); }
                else feedback = action.Label;
            }
            sheet.QueueRedraw(); return;
        }
        if (key is Key.Q or Key.E or Key.Key1 or Key.Key2)
        {
            Save();
            if (key is Key.Q or Key.E) tab = (tab + (key == Key.Q ? 5 : 1)) % 6;
            else categories[tab] = (Cat + (key == Key.Key1 ? Categories[tab].Length-1 : 1)) % Categories[tab].Length;
            Load(); return;
        }
        if (key == Key.F16) { Save(); mark.Sorted = !mark.Sorted; feedback = ""; Reload(); return; }
        if (rows.Count == 0) return;
        if (key is Key.Enter or Key.Space)
        {
            Save(); string id = mark.Id; Reload();
            if (rows.Count != 0 && rows[index].Id == id) Push(rows[index].Name, game.JournalActions(tab,Cat,id,key == Key.Space));
            return;
        }
        Move(key);
    }
    private static bool HasAction(JournalAction action) => action?.DisabledReason == null && (action?.Children != null || action?.Execute != null);
    private static JournalAction FirstAction(IReadOnlyList<JournalAction> actions)
    {
        if (actions == null) return null;
        for (int i = 0; i < actions.Count; i++) if (HasAction(actions[i])) return actions[i];
        return null;
    }
    private static bool AllInformation(IReadOnlyList<JournalAction> actions)
    {
        if (actions == null || actions.Count == 0) return false;
        for (int i = 0; i < actions.Count; i++) if (!actions[i].Information) return false;
        return true;
    }
    private bool SelectedMenuActionIsExecutable() => menus.TryPeek(out var menu)
        && menu.Index >= 0 && menu.Index < menu.Actions.Count && HasAction(menu.Actions[menu.Index]);
    private void Push(string title, IReadOnlyList<JournalAction> actions)
    {
        if (actions == null || actions.Count == 0) feedback = "当前没有可用操作";
        else if (FirstAction(actions) == null && AllInformation(actions)) menus.Push(new Menu { Title = title, Actions = actions });
        else if (FirstAction(actions) == null && !actions.Any(action => action.DisabledReason != null)) feedback = actions[0].Label;
        else menus.Push(new Menu { Title = title, Actions = actions });
        Present();
    }
    private void Move(Key key)
    {
        bool horizontal = key is Key.Left or Key.Right;
        if (!horizontal && key is not (Key.Up or Key.Down)) return;
        int sign = key is Key.Left or Key.Up ? -1 : 1;
        Rect2I from = cells[index]; int best = index; float score = float.MaxValue;
        for (int i = 0; i < cells.Count; i++)
        {
            Rect2I to = cells[i];
            if (horizontal && to.Position.Y / Lines != Page) continue;
            var delta = (Vector2)(to.Position-from.Position) + (Vector2)(to.Size-from.Size)*.5f;
            float along = (horizontal ? delta.X : delta.Y)*sign;
            if (along <= 0) continue;
            int crossStart = horizontal ? to.Position.Y : to.Position.X, crossEnd = horizontal ? to.End.Y : to.End.X;
            int start = horizontal ? from.Position.Y : from.Position.X, end = horizontal ? from.End.Y : from.End.X;
            if (horizontal && (crossStart >= end || crossEnd <= start)) continue;
            float cost = along + Math.Abs(horizontal ? delta.Y : delta.X)*2;
            if (cost < score) { score = cost; best = i; }
        }
        if (best == index) return;
        index = best; mark.Scroll = 0; feedback = ""; Present();
    }

    private void Box(float x,float y,float w,float h,Color c) => sheet.DrawRect(new Rect2(x,y,w,h),c);
    private void Edge(float x,float y,float w,float h,Color c) => sheet.DrawRect(new Rect2(x,y,w,h),c,false,1);
    private void Text(float x,float y,string s,int size,Color c,float width)
        => sheet.DrawString(font,new Vector2(Mathf.Round(x),Mathf.Round(y)),s ?? "",HorizontalAlignment.Left,width,MirSkin.ScaledSize(size),c);
    private void Badge(int x,int y,string s,int w) { Box(x,y,w,14,new Color("222730")); Edge(x,y,w,14,Line); Text(x+3,y+11,s,11,Gold,w-4); }
    private void DrawSheet()
    {
        Box(0,0,640,360,Ink);

        // Top Row: L1/R1 Tabs + Status
        Box(0,0,640,26,Deep); Box(0,26,640,1,Line);
        Badge(8,5,"L1",20);
        for (int i = 0; i < Tabs.Length; i++)
        {
            int x = 32 + i * 44; bool active = i == tab;
            if (active) { Box(x-2,3,40,20,new Color(0.24f,0.21f,0.15f)); Box(x-2,23,40,2,GoldBright); }
            Text(x+4,17,Tabs[i],12,active ? GoldBright : Muted,34);
        }
        Badge(32 + Tabs.Length * 44, 5, "R1", 20);

        int hp = game.CurrentHealth, max = game.PlayerStats?[Stat.Health] ?? 0;
        long gold = 0;
        foreach (var coin in game.Currencies) if (coin?.Info?.Type == CurrencyType.Gold) { gold = coin.Amount; break; }
        Text(326,17,$"{game.StartInfo?.Name} Lv.{game.PlayerLevel}",11,Paper,90);
        Text(420,17,$"HP {hp}/{max}",10,Paper,70);
        Box(420,22,60,2,new Color("281212"));
        Box(420,22,60*Math.Clamp((float)hp/Math.Max(1,max),0,1),2,new Color("d43b35"));
        Text(495,17,$"负重 {game.BagWeight}/{game.PlayerStats?[Stat.BagWeight]}",10,Muted,65);
        Text(565,17,$"金币 {gold:N0}",10,Gold,70);

        // Category Row: L2/R2 Subcategories + Page indicator + Sort
        Box(0,27,640,22,Ink); Box(0,49,640,1,Line);
        Badge(8,29,"L2",20); int pos = 32;
        foreach (string category in Categories[tab])
        {
            int w = category.Length*12+14; bool active = category == Categories[tab][Cat];
            if (active) { Box(pos,28,w,18,new Color(0.25f,0.22f,0.16f)); Edge(pos,28,w,18,Gold); }
            Text(pos+4,42,category,11,active ? GoldBright : Muted,w-6); pos += w+3;
        }
        Badge(pos+1,29,"R2",20);
        Text(470,42,mark?.Sorted == true ? "排序 · 名称" : "排序 · 默认",10,Muted,80);
        if (mark == null) return;
        Text(555,42,$"{Page+1} / {pages} 页",11,Gold,75);

        DrawRows(); DrawDetail();
        Box(0,324,640,36,Deep); Box(0,324,640,1,Line);
        bool modal = menus.Count != 0;
        if (modal || primaryHint != null) Hint(17,"A",modal ? menus.Peek().Actions[menus.Peek().Index].DisabledReason != null ? "不可穿戴" : SelectedMenuActionIsExecutable() ? "确认" : "说明" : primaryHint);
        Hint(119,"B",modal ? "返回" : "关闭");
        if (!modal)
        {
            if (secondaryHint != null) Hint(185,"X",secondaryHint);
            if (rows.Count > 1) Hint(298,"Y","浏览排序");
            if (scroll.GetVScrollBar().Visible) Text(405,346,"右摇杆 · 滚动详情",11,Muted,129);
        }
        Badge(537,335,"Menu",32); Text(577,347,"关闭",12,Paper,45);
        if (menus.TryPeek(out var m)) DrawModal(m);
    }
    private static string ActionHint(IReadOnlyList<JournalAction> actions, string multiple) =>
        actions == null || actions.Count == 0 ? null : actions.Count == 1 ? actions[0].Label : multiple;
    private void Hint(int x,string key,string label)
    {
        sheet.DrawRect(new Rect2(x,334,16,16),new Color("252b36"));
        sheet.DrawRect(new Rect2(x,334,16,16),Gold,false,1);
        Text(x+3,346,key,11,GoldBright,12);
        const int width = 76;
        Text(x+20,347,FitFooterHint(label, width),12,Paper,width);
    }

    private string FitFooterHint(string label, int width)
    {
        int size = MirSkin.ScaledSize(12);
        if (font.GetStringSize(label, fontSize: size).X <= width) return label;
        int length = label.Length;
        while (length > 0 && font.GetStringSize(label[..length] + "…", fontSize: size).X > width)
            length--;
        return label[..length] + "…";
    }

    private void DrawRows()
    {
        int cols = Cols, lines = Lines, page = Page;
        float cw = 312f/cols, ch = 260f/lines;
        if (cols > 1) for (int j=0;j<lines;j++) for(int i=0;i<cols;i++) Edge(8+i*cw,52+j*ch,cw-4,ch-4,Line);
        for (int i = 0; i < rows.Count; i++)
        {
            var r = cells[i]; if (r.Position.Y/lines != page) continue;
            float x = 8+r.Position.X*cw,y=52+(r.Position.Y%lines)*ch,w=r.Size.X*cw-4,h=Math.Min(r.Size.Y,lines-r.Position.Y%lines)*ch-4;
            var row=Presentation(i,false); bool focus=i==index;
            Box(x,y,w,h,focus ? Selected : Tile); Edge(x,y,w,h,focus ? GoldBright : Line);
            if (focus) Box(x,y,w,h,new Color(0.95f,0.80f,0.40f,0.06f));
            bool list = cols <= 2;
            if (row.Icon != null)
            {
                Vector2 size=row.Icon.GetSize();
                float iconWidth = list ? h-6 : w-6;
                float iconHeight = h-6;
                float scale=Math.Min(iconWidth/Math.Max(1,size.X),iconHeight/Math.Max(1,size.Y)); size*=scale;
                sheet.DrawTextureRect(row.Icon,new Rect2(new Vector2(list ? x+4 : x+(w-size.X)/2,y+(h-size.Y)/2),size),false);
            }
            bool hasBadge = !string.IsNullOrEmpty(row.Badge);
            float badgeW = list && hasBadge ? Math.Min(w*.42f, font.GetStringSize(row.Badge,fontSize:MirSkin.ScaledSize(12)).X+6) : 0;
            if (list || row.Icon == null)
            {
                float inset=list && row.Icon != null ? h+1 : 5;
                Text(x+inset,y+h*.5f+4,row.Name,cols==1 ? 13 : 11,Paper,Math.Max(1,w-inset-badgeW-3));
            }
            if (row.Id.StartsWith("equipped:", StringComparison.Ordinal))
            {
                Box(x+2,y+2,28,15,Gold);
                Text(x+4,y+14,"已穿",12,Ink,26);
            }
            else if (hasBadge) Text(list ? x+w-badgeW : x+4,list ? y+h*.5f+4 : y+h-2,row.Badge,12,Gold,list ? badgeW-2 : w-7);
            if (focus) Box(x,y,3,8,Gold);
        }
        if (rows.Count == 0) Text(24,171,"此分类暂无记录",13,Muted,255);
        int wornCount = rows.Count(row => row.Id.StartsWith("equipped:", StringComparison.Ordinal));
        string countText = wornCount == 0 ? $"{rows.Count} 项 · {Categories[tab][Cat]}" : $"背包 {rows.Count-wornCount} 件 · 已穿 {wornCount} 件";
        Text(12,318,string.IsNullOrEmpty(feedback) ? countText : feedback,10,string.IsNullOrEmpty(feedback) ? Muted : Gold,300);
    }
    private void DrawDetail()
    {
        int top=CardTop;
        Box(326,52,306,264,Deep); Edge(326,52,306,264,Line);
        if (Preview)
        {
            int hp = game.CurrentHealth, max = game.PlayerStats?[Stat.Health] ?? 0;
            Text(336,72,game.StartInfo?.Name ?? "",14,GoldBright,130);
            Text(336,92,$"Lv.{game.PlayerLevel} · {game.StartInfo?.Class}",11,Paper,130);
            Text(336,110,$"生命 {hp}/{max}",10,new Color("ff8080"),130);
            Text(336,128,$"攻击 {game.PlayerStats?[Stat.MinDC]}-{game.PlayerStats?[Stat.MaxDC]}",10,Muted,130);
        }
        else if (rows.Count > 0)
        {
            var row = rows[index];
            Text(336,72,$"{Tabs[tab]}  /  {Categories[tab][Cat]}",12,Gold,170);
            if (tab == 2 || questPreview != null)
            {
                var art = questPreview ?? row.Icon;
                if (art != null)
                {
                    Vector2 size = art.GetSize(); float scale = Math.Min(115f/Math.Max(1,size.X),65f/Math.Max(1,size.Y));
                    sheet.DrawTextureRect(art,new Rect2(new Vector2(550,96)-size*scale/2,size*scale),false);
                }
                Text(336,96,row.Badge,13,Paper,160);
            }
            else Text(496,72,row.Badge,11,Muted,120);
        }
        Box(326,top,306,316-top,Ink); Box(326,top,306,1,Line);
        Text(336,top+18,rows.Count == 0 ? Categories[tab][Cat] : rows[index].Name,13,GoldBright,285);
    }
    private void DrawModal(Menu m)
    {
        Box(0,0,640,360,new Color(0,0,0,.78f));
        const int visible = 4, step = 56;
        int count=Math.Min(visible,m.Actions.Count),h=50+count*step,y=(324-h)/2,start=m.Index/visible*visible;
        Box(140,y,360,h,Ink); Edge(140,y,360,h,Gold);
        Box(140,y,360,30,Deep); Box(140,y+29,360,1,Line);
        Text(154,y+21,m.Title,14,GoldBright,330);
        for(int k=0;k<count && start+k<m.Actions.Count;k++)
        {
            int n=start+k,ay=y+36+k*step;
            bool sel = n == m.Index;
            Box(150,ay,340,step-4,sel ? Selected : Deep);
            Edge(150,ay,340,step-4,sel ? GoldBright : Line);
            var action = m.Actions[n];
            bool disabled = action.DisabledReason != null;
            sheet.DrawMultilineString(font,new Vector2(158,Mathf.Round(ay+16)),action.Label,HorizontalAlignment.Left,322,MirSkin.ScaledSize(12),disabled ? 1 : 3,disabled ? Muted : sel ? GoldBright : Paper);
            if (disabled) sheet.DrawMultilineString(font,new Vector2(158,Mathf.Round(ay+33)),action.DisabledReason,HorizontalAlignment.Left,322,MirSkin.ScaledSize(12),1,Muted);
        }
    }
}
