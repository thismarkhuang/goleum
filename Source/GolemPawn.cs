using RimWorld;
using System.Collections.Generic;
using System.Linq;
using Verse;

namespace Goleum;

public sealed class GolemPawn : Pawn
{
    private bool configured;

    protected override void TickInterval(int delta)
    {
        // RimWorld only honors PerfectMemory in skill decay when Anomaly is active.
        // In Core-only games, preserve skill progress across the vanilla pawn tick.
        if (ModsConfig.AnomalyActive || skills?.skills == null)
        {
            base.TickInterval(delta);
            return;
        }

        var records = skills.skills;
        Span<int> levels = stackalloc int[records.Count];
        Span<float> experience = stackalloc float[records.Count];
        for (var i = 0; i < records.Count; i++)
        {
            levels[i] = records[i].levelInt;
            experience[i] = records[i].xpSinceLastLevel;
        }

        base.TickInterval(delta);

        for (var i = 0; i < records.Count; i++)
        {
            var record = records[i];
            if (record.levelInt < levels[i] ||
                (record.levelInt == levels[i] && record.xpSinceLastLevel < experience[i]))
            {
                record.levelInt = levels[i];
                record.xpSinceLastLevel = experience[i];
            }
        }
    }

    public override void SpawnSetup(Map map, bool respawningAfterLoad)
    {
        base.SpawnSetup(map, respawningAfterLoad);
        ConfigureIfNeeded();
        EnsureHulkBodyType();
        FixLegacyName();
        EnsurePerfectMemory();
        RemoveLegacyScepter();
    }

    public override void ExposeData()
    {
        base.ExposeData();
        Scribe_Values.Look(ref configured, "goleumConfigured", false);
    }

    public void ConfigureIfNeeded()
    {
        if (configured) return;
        var soldier = def.defName == "Goleum_Soldier";
        if (def.defName != "Goleum_Working" && !soldier) return;

        Name = new NameSingle(NextClassName(soldier ? "Soldier" : "Worker"));
        if (story != null)
        {
            story.Childhood = DefDatabase<BackstoryDef>.GetNamed("Goleum_Shaped");
            story.Adulthood = DefDatabase<BackstoryDef>.GetNamed("Goleum_Awakened");
            foreach (var trait in story.traits.allTraits.ToList())
                story.traits.RemoveTrait(trait, true);
            EnsurePerfectMemory();
        }

        RestoreMind();
        if (skills != null)
        {
            foreach (var skill in DefDatabase<SkillDef>.AllDefsListForReading)
            {
                var level = soldier
                    ? skill.defName == "Shooting" ? 15 : skill.defName == "Melee" ? 10 : 0
                    : skill.defName is "Shooting" or "Melee" ? 5 : 10;
                skills.GetSkill(skill).Level = level;
            }
        }

        if (workSettings != null)
        {
            workSettings.EnableAndInitializeIfNotAlreadyInitialized();
            foreach (var workType in DefDatabase<WorkTypeDef>.AllDefsListForReading)
                workSettings.SetPriority(workType, soldier ? 0 : 3);
        }

        // Pawn generation can assign gear independently of this pawn's bills.
        // Clear generated equipment once; player-equipped weapons survive later spawns.
        equipment?.DestroyAllEquipment(DestroyMode.Vanish);
        configured = true;
    }

    private void EnsureHulkBodyType()
    {
        if (story != null)
            story.bodyType = BodyTypeDefOf.Hulk;
    }

    public void RestoreMind()
    {
        var inertMind = DefDatabase<HediffDef>.GetNamed("Goleum_InertMind");
        if (health.hediffSet.GetFirstHediffOfDef(inertMind) == null)
            health.AddHediff(inertMind);
        needs?.AddOrRemoveNeedsAsAppropriate();
    }

    private void EnsurePerfectMemory()
    {
        if (story?.traits == null) return;
        var memory = DefDatabase<TraitDef>.GetNamed("PerfectMemory");
        if (!story.traits.HasTrait(memory))
            story.traits.GainTrait(new Trait(memory));
    }

    private void RemoveLegacyScepter()
    {
        var weapon = equipment?.Primary;
        if (weapon?.def.defName == "Goleum_Stonecaster")
            equipment!.DestroyEquipment(weapon);
    }

    private void FixLegacyName()
    {
        var role = def.defName == "Goleum_Soldier" ? "Soldier" : "Worker";
        var oldName = Name?.ToStringShort;
        if (oldName != null && oldName.StartsWith(role + " ")
            && int.TryParse(oldName.Substring(role.Length + 1), out var number) && number > 999)
            Name = new NameSingle(NextClassName(role));
    }

    private string NextClassName(string role)
    {
        var used = new HashSet<int>();
        if (Map != null)
        {
            foreach (var pawn in Map.mapPawns.AllPawnsSpawned)
            {
                if (pawn == this || pawn.def != def) continue;
                var name = pawn.Name?.ToStringShort;
                if (name != null && name.StartsWith(role + " ")
                    && int.TryParse(name.Substring(role.Length + 1), out var number))
                    used.Add(number);
            }
        }

        var next = 1;
        while (used.Contains(next)) next++;
        return $"{role} {next}";
    }
}
