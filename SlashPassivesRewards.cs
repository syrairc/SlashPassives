namespace SlashPassives;

public record Reward(int Act, string Source, string Text, string[] Flags, (string Stat, int Amount)? Bonus);

public enum RewardStatus { Have, Pending, Missed, Unknown }

public partial class SlashPassives
{
    static readonly string[] StatLabels = ["Skill points", "Spirit", "Cold res", "Fire res", "Lightning res", "Life", "Life %", "Mana %"];

    static readonly Reward[] Rewards =
    [
        new(1, "Beira of the Rotten Pack", "Grants +10% to Cold Resistance", ["CroneDropUsed"], ("Cold res", 10)),
        new(1, "Crowbell", "+2 weapon set points", ["CrowbellSkillBookUsed"], ("Skill points", 2)),
        new(1, "King in the Mists", "Grants +30 to Maximum Spirit", ["SpiritDraught1Used"], ("Spirit", 30)),
        new(1, "Una's Lute", "+2 weapon set points", ["UnaSkillBookUsed"], ("Skill points", 2)),
        new(1, "Renly's tools", "Salvage bench", [], null),
        new(1, "Candlemass", "Grants +20 to Maximum Life", ["ManorGargoyleUsed"], ("Life", 20)),
        new(2, "Kabala", "+2 weapon set points", ["SerpentClanCasterBossDropUsed"], ("Skill points", 2)),
        new(2, "Clan relics", "+1 charm slot (swappable bonus)", ["MedallionSerpentClanUsed", "MedallionHyenaClanUsed", "OneMedallionUsed"], null),
        new(2, "Final Letter", "+2 weapon set points", ["FinalLetterSkillBookUsed"], ("Skill points", 2)),
        new(2, "Sisters of Garukhan", "+10% lightning resistance", ["KinarhaShrineActivated"], ("Lightning res", 10)),
        new(3, "Mighty Silverfist", "+2 weapon set points", ["QuadrillaBossSkillBookUsed"], ("Skill points", 2)),
        new(3, "Venom Draught", "Stun / ailment threshold or mana regen (choice)", ["SnakeLadyPotionUsed1", "SnakeLadyPotionUsed2", "SnakeLadyPotionUsed3"], null),
        new(3, "Blackjaw", "Grants +10% to Fire Resistance", ["SoulCoreConsumableUsed"], ("Fire res", 10)),
        new(3, "Ignagduk, the Bog Witch", "Grants +30 to Maximum Spirit", ["SpiritDraught2Used"], ("Spirit", 30)),
        new(3, "Mektul (talk to Oswald)", "Reforging bench", ["TreasureVaultHamerDelivered"], null),
        new(3, "Sacrificial Heart", "+2 weapon set points", ["SacrificialHeartDestroyed"], ("Skill points", 2)),
        new(4, "Omniphobia (Dark Mists)", "+2 weapon set points", ["A4BlindBeastSkillBookUsed"], ("Skill points", 2)),
        new(4, "Great White One", "Kaom's or Rakiata's lesson (choice)", ["Act4KaomTotemUsed", "Act4RakiataTotemUsed"], null),
        new(4, "Silent Hall", "+5% maximum mana", ["NavaliCorpseActivated"], ("Mana %", 5)),
        new(4, "Tawhoa's trial", "+5 dex or +5% lightning res (choice)", ["Tattoo1Used", "Tattoo1_2Used"], null),
        new(4, "Tasalio's trial", "+5 int or +5% cold res (choice)", ["Tattoo2Used", "Tattoo2_2Used"], null),
        new(4, "Ngamahu's trial", "+5 str or +5% fire res (choice)", ["Tattoo3Used", "Tattoo3_2Used"], null),
        new(4, "Yama the White", "+2 weapon set points", ["A4Tattoo4Used"], ("Skill points", 2)),
        new(4, "Goddess of Justice", "Flask recovery (swappable)", ["GoddessOfJusticePoweredReceivedBefore", "JusticeScaleActive1", "JusticeScaleActive2"], null),
        new(5, "Mysterious Vial", "Grants 5% increased Maximum Life", ["WaterWheelVialUsed"], ("Life %", 5)),
        new(5, "Armando, the Showman", "+2 weapon set points", ["DwarvenPipeBossSkillBookUsed"], ("Skill points", 2)),
        new(5, "Thrax, Cyclops of Trarthus", "+2 weapon set points", ["CyclopsBossSkillBookUsed"], ("Skill points", 2)),
        new(5, "Gemcrust Skull", "Grants +40 to Maximum Spirit", ["GemcrustSkullUsed"], ("Spirit", 40)),
        new(6, "Oriana", "+2 weapon set points", ["OrianaSkillBookUsed"], ("Skill points", 2)),
        new(6, "The Beast (tell Doryani)", "+2 weapon set points", ["BeastKilledSkillBookUsed"], ("Skill points", 2)),
    ];
}
