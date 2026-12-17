using System;
using System.Collections.Generic;
using System.Drawing;
using System.Numerics;
using ExileCore2;
using ExileCore2.Shared.Enums;

namespace SlashPassives;

public partial class SlashPassives : BaseSettingsPlugin<SlashPassivesSettings>
{
    const long IntervalMs = 1000;
    static readonly string[] Numerals = ["I", "II", "III", "IV", "V", "VI"];
    static readonly Vector4 HaveColor = ToVector(Color.FromArgb(255, 80, 230, 80));
    static readonly Vector4 MissedColor = ToVector(Color.FromArgb(255, 255, 60, 60));

    readonly HashSet<string> unresolved = [];
    readonly List<string> totalLines = [];
    readonly List<(int Act, string Text, RewardStatus Status)> rows = [];
    Dictionary<string, int> flagIndexes;
    long nextAt;
    bool ready;

    public override bool Initialise()
    {
        Name = "SlashPassives";
        return true;
    }

    public override void DrawSettings()
    {
        Update();
        if (!ready)
        {
            ImGui.TextUnformatted("Not in game");
            return;
        }

        foreach (var line in totalLines) ImGui.TextUnformatted(line);

        var act = 0;
        foreach (var row in rows)
        {
            if (row.Act != act)
            {
                act = row.Act;
                ImGui.SeparatorText($"ACT {Numerals[act - 1]}");
            }

            var colored = row.Status is RewardStatus.Have or RewardStatus.Missed;
            if (colored) ImGui.PushStyleColor(ImGuiCol.Text, row.Status == RewardStatus.Have ? HaveColor : MissedColor);
            ImGui.TextUnformatted(row.Text);
            if (colored) ImGui.PopStyleColor();
        }
    }

    static Vector4 ToVector(Color color) => new(color.R / 255f, color.G / 255f, color.B / 255f, color.A / 255f);

    void Update()
    {
        if (!GameController.InGame || GameController.IsLoading)
        {
            Clear();
            return;
        }

        var now = Environment.TickCount64;
        if (now < nextAt) return;
        nextAt = now + IntervalMs;

        var live = GameController.IngameState?.ServerData?.QuestFlags;
        if (live == null || live.Count == 0 || !ResolveFlags())
        {
            ready = false;
            return;
        }

        bool? IsSet(string flag)
        {
            if (flagIndexes.TryGetValue(flag, out var index)) return live.TryGetValue((QuestFlag)index, out var value) && value;
            if (unresolved.Add(flag)) LogError($"SlashPassives: flag {flag} not resolvable");
            return null;
        }

        var have = new int[StatLabels.Length];
        var total = new int[StatLabels.Length];
        rows.Clear();
        foreach (var reward in Rewards)
        {
            var known = false;
            var owned = false;
            foreach (var flag in reward.Flags)
            {
                var set = IsSet(flag);
                if (set == null) continue;
                known = true;
                owned |= set.Value;
            }

            var actFlag = reward.Act == 6 ? "Act6BossCompleteOrInEndgameTown" : $"Act{reward.Act}BossCompleteOrInAct{reward.Act + 1}Town";
            var actDone = IsSet(actFlag) == true;
            var status = !known ? RewardStatus.Unknown : owned ? RewardStatus.Have : actDone ? RewardStatus.Missed : RewardStatus.Pending;

            var text = $"{reward.Source}: {reward.Text}";
            if (status == RewardStatus.Unknown) text = $"? {text}";
            if (status == RewardStatus.Missed) text = $"{text} (missed)";
            rows.Add((reward.Act, text, status));

            if (reward.Bonus is not { } bonus) continue;
            var stat = Array.IndexOf(StatLabels, bonus.Stat);
            total[stat] += bonus.Amount;
            if (status == RewardStatus.Have) have[stat] += bonus.Amount;
        }

        totalLines.Clear();
        for (var i = 0; i < StatLabels.Length; i++)
            if (total[i] != 0) totalLines.Add($"{StatLabels[i]} {have[i]}/{total[i]}");

        ready = true;
    }

    bool ResolveFlags()
    {
        if (flagIndexes != null) return true;

        var entries = GameController.Game.Files.QuestFlags?.EntriesList;
        if (entries == null || entries.Count == 0) return false;

        var indexes = new Dictionary<string, int>(entries.Count);
        foreach (var entry in entries)
        {
            var id = entry.Id;
            if (id != null) indexes.TryAdd(id, entry.Index);
        }
        foreach (var entry in entries) indexes.TryAdd(((QuestFlag)entry.Index).ToString(), entry.Index);
        flagIndexes = indexes;
        return true;
    }

    void Clear()
    {
        ready = false;
        nextAt = 0;
        rows.Clear();
        totalLines.Clear();
    }
}
