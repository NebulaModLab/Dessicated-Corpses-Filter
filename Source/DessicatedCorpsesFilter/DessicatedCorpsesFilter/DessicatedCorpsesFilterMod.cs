using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using RimWorld;
using UnityEngine;
using Verse;

namespace DessicatedCorpsesFilter
{
    public class DessicatedCorpsesFilterMod : Mod
    {
        public DessicatedCorpsesFilterMod(ModContentPack content) : base(content) { }
    }

    public class SpecialThingFilterWorker_IsDessicated : SpecialThingFilterWorker
    {
        public override bool Matches(Thing t) => RottableUtility.IsDessicated(t);

    }

    public class SpecialThingFilterWorker_IsNotDessicated : SpecialThingFilterWorker
    {
        public override bool Matches(Thing t) => !RottableUtility.IsDessicated(t);

    }
}
