using System.Collections.Generic;

namespace HardcoreLoot.Utils
{
    internal static class QuestTurnInItems
    {
        private static readonly HashSet<string> TemplateIds =
        [
            "5a38e6bac4a2826c6e06d79b", // TOZ-106
            "59e7635f86f7742cbf2c1095", // Module-3M body armor

            // The Punisher
            "572b7fa524597762b747ce82", // Lower half-mask
            "57e26fc7245977162a14b800", // Bars A-2607 95Kh18 knife
            "5448bd6b4bdc2dfc2f8b4569", // Makarov PM
            "579204f224597773d619e051", // Makarov PM (t)

            // Vitamins - Part 2
            "59e7715586f7742ee5789605", // Respirator

            // The Huntsman Path
            "5b3b713c5acfc4330140bd8d", // Golden TT
            "5c0e874186f7745dc7616606", // Killa's Maska helmet
            "60a7acf20c5cb24b01346648", // BOSS cap
            "6540d2162ae6d96b540afcaf", // PR-Taran police baton

            // Night Sweep
            "5fc64ea372b0dd78d51159dc", // Cultist knife

            // Sew it Good
            "59e763f286f7742ee57895da", // Pilgrim backpack
            "5648a69d4bdc2ded0b8b457b", // BlackRock chest rig

            // Special Offer
            "5e997f0b86f7741ac73993e2", // Sanitar's bag
            "609e860ebd219504d8507525", // Tagilla Edition AVS plate carrier
            "628baf0b967de16aab5a4f36", // Goons Edition LBT-1961A rig
            "628bc7fb408e2b2e9c0801b1", // NICE COMM backpack
            "628b9c7d45122232a872358f", // Goons Edition CPC plate carrier

            // Collector items
            "5bc9c1e2d4351e00367fbcf0", // Antique axe
            "5bd073a586f7747e6f135799", // Fake mustache
            "5bd073c986f7747f627e796c", // Kotton beanie
            "5e54f79686f7744022011103", // Pestily plague mask
            "5e54f76986f7740366043752", // Shroud half-mask
            "60b0f988c4449e4cb624c1da", // Evasion armband
            "5fd8d28367cb5e077335170f", // Smoke balaclava
            "62a09e410b9d3c46de5b6e78", // JohnB Liquid DNB glasses
            "62a09dd4621468534a797ac7", // Baddie's red beard
            "62a09d79de7ac81993580530", // DRD body armor
            "62a09e08de7ac81993580532" // Glorious E armored mask
        ];

        internal static bool Contains(string templateId)
        {
            return TemplateIds.Contains(templateId);
        }
    }
}
