using RimWorld;
using System.Linq;
using Verse;

namespace Goleum;

public sealed class GolemPawn : Pawn
{
    private bool configured;

    public override void SpawnSetup(Map map, bool respawningAfterLoad)
    {
        base.SpawnSetup(map, respawningAfterLoad);
        ConfigureIfNeeded();
        EnsureArmament();
    }

    public override void TickRare()
    {
        base.TickRare();
        EnsureArmament();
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

        Name = new NameSingle($"{(soldier ? "Soldier" : "Worker")} {thingIDNumber}");
        if (story != null)
        {
            story.Childhood = DefDatabase<BackstoryDef>.GetNamed("Goleum_Shaped");
            story.Adulthood = DefDatabase<BackstoryDef>.GetNamed("Goleum_Awakened");
            foreach (var trait in story.traits.allTraits.ToList())
                story.traits.RemoveTrait(trait, true);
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

        configured = true;
    }

    public void RestoreMind()
    {
        var inertMind = DefDatabase<HediffDef>.GetNamed("Goleum_InertMind");
        if (health.hediffSet.GetFirstHediffOfDef(inertMind) == null)
            health.AddHediff(inertMind);
        needs?.AddOrRemoveNeedsAsAppropriate();
    }

    private void EnsureArmament()
    {
        if (Dead || def.defName != "Goleum_Soldier" || equipment == null || equipment.Primary != null)
            return;

        var weapon = ThingMaker.MakeThing(DefDatabase<ThingDef>.GetNamed("Goleum_Stonecaster")) as ThingWithComps;
        if (weapon != null)
            equipment.AddEquipment(weapon);
    }
}
