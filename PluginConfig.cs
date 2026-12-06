using System.Runtime.CompilerServices;
using IPA.Config.Stores;

[assembly: InternalsVisibleTo(GeneratedStore.AssemblyVisibilityTarget)]

namespace MoreButtonsPC
{
    public class PluginConfig
    {
        public static PluginConfig Instance { get; set; }

        public virtual bool Enabled { get; set; } = true;
        public virtual bool OneTimeShift { get; set; } = true;
        public virtual bool TintCaps { get; set; } = true;
    }
}
