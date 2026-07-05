using FrooxEngine;
using ResoniteModLoader;

namespace UserspaceSync
{
    public class UserspaceSync : ResoniteMod
    {
        public override string Name => "UserspaceSync";
        public override string Author => "Cloud_Jumper";
        public override string Version => "1.0.0";
        public override string Link => "https://github.com/0xFLOATINGPOINT/UserspaceSync";

        public static bool RefAdded = false;
        public static CopyTransformFromWorld copyTransformFromWorld = null;
        public static Slot FocusedWorldRootSlot = null;

        public override void OnEngineInit()
        {
            Engine.Current.WorldManager.WorldAdded += InitializeWorld;
            Engine.Current.WorldManager.WorldFocused += WorldFocusedUpdate;
            
        }
        private static void UserspaceInit(World world)
        {
            world.RunSynchronously(() =>
            {
                Slot UserspaceRootSlot = Userspace.UserspaceWorld.RootSlot;
                Slot ProxySlot;
                ProxySlot = UserspaceRootSlot.AddSlot("WorldSpaceRootProxyTransform (MOD)", false);
                ProxySlot.OrderOffset = long.MinValue;
                UserspaceSync.copyTransformFromWorld = ProxySlot.AttachComponent<CopyTransformFromWorld>();
                UserspaceSync.copyTransformFromWorld.Source = UserspaceSync.FocusedWorldRootSlot;
            });
        }
        private static void InitializeWorld(World world)
        {
            world.RunSynchronously(() =>
            {
                if (UserspaceSync.RefAdded == false)
                {
                    UserspaceSync.FocusedWorldRootSlot = world.RootSlot;
                    UserspaceSync.RefAdded = true;
                    UserspaceInit(Userspace.UserspaceWorld);
                }
            });
        }
        private static void WorldFocusedUpdate(World world)
        {
            world.RunSynchronously(() =>
            {
                UserspaceSync.FocusedWorldRootSlot = world.RootSlot;
                UserspaceFocusedUpdate(Userspace.UserspaceWorld);
            });
        }
        private static void UserspaceFocusedUpdate(World world)
        {
            world.RunSynchronously(() =>
            {
                UserspaceSync.copyTransformFromWorld.Source = UserspaceSync.FocusedWorldRootSlot;
            });
        }
    }
}