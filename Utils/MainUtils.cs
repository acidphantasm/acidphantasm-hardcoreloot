using Comfort.Common;
using EFT;

namespace HardcoreLoot.Utils
{
    internal static class MainUtils
    {
        internal static bool IsGroupedWithMainPlayer(this Player player)
        {
            var groupId = Singleton<GameWorld>.Instance?.MainPlayer?.GroupId;
            return !string.IsNullOrEmpty(groupId) && player.GroupId == groupId;
        }
    }
}
