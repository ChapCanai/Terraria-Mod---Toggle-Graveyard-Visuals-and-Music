using System;
using System.Reflection;
using Mono.Cecil.Cil;
using MonoMod.Cil;
using MonoMod.RuntimeDetour;
using Terraria;
using Terraria.ModLoader;

namespace ToggleGraveyardVisualsAndMusic.Common
{
    public class GraveyardMusicSystem : ModSystem
    {
        bool TryGetMethod(string method_name, out MethodInfo method)
        {
            method = typeof(Main).GetMethod(
                method_name,
                BindingFlags.Instance | BindingFlags.NonPublic
            );
            return TryValidate(method, $"Could not find {method_name}");
        }

        // =======================================================================================

        ILHook musicHook;
        ILHook otherworldMusicHook;

        public override void Load()
        {
            if (TryGetMethod("UpdateAudio_DecideOnNewMusic", out var music_method))
                musicHook = new(music_method, TryEditGraveyardChecks);

            if (TryGetMethod("UpdateAudio_DecideOnTOWMusic", out var otherworld_music_method))
                otherworldMusicHook = new(otherworld_music_method, TryEditOtherworldGraveyardChecks);
        }

        public override void Unload()
        {
            musicHook?.Dispose();
            musicHook = null;

            otherworldMusicHook?.Dispose();
            otherworldMusicHook = null;
        }

        // =======================================================================================

        bool HasVirtualCall(ILCursor cursor, string call_name) =>
            cursor.TryGotoNext(MoveType.After, i => i.MatchCallvirt<Player>(call_name));

        bool HasGraveyardCheck(ILCursor cursor) => HasVirtualCall(cursor, "get_ZoneGraveyard");

        void EditCurrentGraveyardCheck(ILCursor cursor)
        {
            cursor.EmitDelegate<Func<bool, bool>>(zoneGraveyard =>
                zoneGraveyard && Config.Instance.ToggleMusic
            );
        }

        void TryEditGraveyardCheck(ILContext il, int which_target = 1)
        {
            if (which_target <= 0) { LogError($"Invalid target number: {which_target}"); return; }

            ILCursor cursor = new(il);

            int count = 0;
            while (HasGraveyardCheck(cursor))
            {
                count++;
                if (count != which_target) continue;

                EditCurrentGraveyardCheck(cursor);
                return;
            }

            LogError($"Could not find ZoneGraveyard check number {which_target}, because it has {count}");
        }

        // =======================================================================================

        void TryEditGraveyardChecks(ILContext il)
        {
            TryEditGraveyardCheck(il, 4); // edit the 4th check
        }

        void TryEditOtherworldGraveyardChecks(ILContext il)
        {
            TryEditGraveyardCheck(il); // edit the 1st check
        }

        // =======================================================================================

        void Log(string msg, string prefix = $"{nameof(GraveyardMusicSystem)}: ") => Mod.Logger.Info(prefix + msg);
        void LogError(string msg, string prefix = $"{nameof(GraveyardMusicSystem)}: ") => Mod.Logger.Error(prefix + msg);

        // =======================================================================================

        bool TryValidate<T>(T what, string error_msg)
        {
            if (what is null)
            {
                LogError(error_msg);
                return false;
            }
            return true;
        }
    }
}
