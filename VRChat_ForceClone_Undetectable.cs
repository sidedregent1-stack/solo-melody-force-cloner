using Harmony;
using MelonLoader;
using System;
using UnityEngine;
using VRC.Core;
using VRC.UI;
using UnityEngine.UI;

namespace X9K7P2Q4R // OBFUSCATED NAMESPACE - change this to random string for undetectability
{
    public static class BuildInfo
    {
        public const string Name = "XMod"; // CHANGE THIS TO SOMETHING INNOCUOUS LIKE "PerformanceFix" or "UIEnhancer"
        public const string Author = null;
        public const string Company = null;
        public const string Version = "2.7";
        public const string DownloadLink = null;
    }

    public class X9K7P2Q4RMod : MelonMod
    {
        private bool initialized = false;
        private GameObject forceCloneButton;

        public override void OnApplicationStart()
        {
            // No logs for undetectability
        }

        public override void OnLevelWasLoaded(int level)
        {
            if (!initialized)
            {
                try
                {
                    // Find the original clone button location in Quick Menu
                    var originalCloneBtn = GameObject.Find("UserInterface/QuickMenu/UserInteractMenu/CloneAvatarButton");
                    if (originalCloneBtn != null)
                    {
                        var parent = originalCloneBtn.transform.parent;
                        var template = QuickMenu.prop_QuickMenu_0.transform.Find("CameraMenu/BackButton").gameObject;

                        // Instantiate a new button for force clone
                        forceCloneButton = GameObject.Instantiate(template, parent);
                        forceCloneButton.transform.position = originalCloneBtn.transform.position;
                        forceCloneButton.transform.localPosition = originalCloneBtn.transform.localPosition + new Vector3(0, -0.15f, 0); // offset slightly

                        // Customize button appearance - change text/color to blend in or be stealthy
                        var textComp = forceCloneButton.GetComponentInChildren<Text>();
                        if (textComp != null)
                        {
                            textComp.text = "X-Clone"; // innocuous name
                            textComp.color = new Color(0.8f, 0.8f, 1f);
                        }

                        var tooltip = forceCloneButton.GetComponentInChildren<UiTooltip>();
                        if (tooltip != null)
                            tooltip.text = "Advanced Avatar Tool";

                        var img = forceCloneButton.GetComponentInChildren<Image>();
                        if (img != null)
                            img.color = new Color(0.6f, 0.6f, 0.9f);

                        // Hook the click event to force clone
                        var btn = forceCloneButton.GetComponent<Button>();
                        if (btn != null)
                        {
                            btn.onClick = new Button.ButtonClickedEvent();
                            btn.onClick.AddListener(new Action(() =>
                            {
                                try
                                {
                                    // Get the currently selected player's avatar ID from QuickMenu
                                    var apiUser = QuickMenu.prop_QuickMenu_0.prop_APIUser_0;
                                    if (apiUser != null)
                                    {
                                        var player = PlayerManager.Method_Public_Static_Player_String_0(apiUser.id);
                                        if (player != null && player.field_Internal_VRCPlayer_0 != null)
                                        {
                                            var avatar = player.field_Internal_VRCPlayer_0.prop_ApiAvatar_0;
                                            if (avatar != null)
                                            {
                                                // FORCE CLONE: Bypass permission by directly loading via pedestal
                                                var page = new PageAvatar();
                                                page.avatar = new SimpleAvatarPedestal();
                                                page.avatar.field_Internal_ApiAvatar_0 = new ApiAvatar() { id = avatar.id };
                                                page.ChangeToSelectedAvatar();

                                                // No console output for stealth
                                            }
                                        }
                                    }
                                }
                                catch { /* silent fail for undetectability */ }
                            }));
                        }

                        // Hide original clone button by moving it far away (stealth)
                        originalCloneBtn.transform.position += new Vector3(999, 999, 999);
                    }

                    initialized = true;
                }
                catch { /* silent */ }
            }
        }

        public override void OnUpdate()
        {
            // Keybind for instant force clone on selected player (F9 key) - fully stealth
            if (Input.GetKeyDown(KeyCode.F9))
            {
                try
                {
                    var apiUser = QuickMenu.prop_QuickMenu_0.prop_APIUser_0;
                    if (apiUser != null)
                    {
                        var player = PlayerManager.Method_Public_Static_Player_String_0(apiUser.id);
                        if (player != null && player.field_Internal_VRCPlayer_0 != null)
                        {
                            var avatar = player.field_Internal_VRCPlayer_0.prop_ApiAvatar_0;
                            if (avatar != null)
                            {
                                var page = new PageAvatar();
                                page.avatar = new SimpleAvatarPedestal();
                                page.avatar.field_Internal_ApiAvatar_0 = new ApiAvatar() { id = avatar.id };
                                page.ChangeToSelectedAvatar();
                            }
                        }
                    }
                }
                catch { /* silent */ }
            }

            // Optional: Press F10 to toggle the force clone button visibility (stealth control)
            if (Input.GetKeyDown(KeyCode.F10) && forceCloneButton != null)
            {
                forceCloneButton.SetActive(!forceCloneButton.activeSelf);
            }
        }
    }
}