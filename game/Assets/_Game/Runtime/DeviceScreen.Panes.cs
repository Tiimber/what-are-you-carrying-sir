using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;
using Wayc.Rules;

namespace Wayc.Game
{
    /// <summary>The other brand of laptop. It comes with a paperclip who wants to help, and it is better not to let him.</summary>
    public sealed partial class DeviceScreen
    {
        private readonly HashSet<string> offered = new HashSet<string>();
        private VisualElement clip;
        private bool crashed;

        /// <summary>It stopped working while the owner was watching.</summary>
        public event Action Crashed;

        private bool RunsPanes => device.Kind == DeviceKind.Panes;

        private void StartPanes()
        {
            offered.Clear();
            crashed = false;
            Boot("Panes", "Starting. Now is a good time for coffee.", Desktop);
        }

        private void AddTaskbar(VisualElement page)
        {
            VisualElement bar = Box(page, "taskbar");
            Label begin = Text(bar, "Begin", "begin");
            Text(bar, "Tuesday, probably", "tray-clock");
            taps[begin] = () => Offer(page, "It looks like you want to begin. The Begin button is only used for ending things.", true);
            if (crashed) Offer(page, "Welcome back! That was not me.");
            else Offer(page, "Hello! I am Clampy. It looks like this is not your computer. Would you like help?");
        }

        private void Advise(VisualElement page, DiskFile file)
        {
            if (!RunsPanes) return;
            Offer(page, file.Kind switch
            {
                FileKind.Folder => "It looks like you are looking through somebody's things. Would you like to look faster?",
                FileKind.Film when file.IsPirated => "It looks like a crime. Would you like to make a copy?",
                FileKind.Film => "It looks like you are watching a film. Would you like to know how it ends?",
                FileKind.Photo => "It looks like a photo. Would you like to print 400 of them?",
                _ => "It looks like you are writing a letter. You are not, but it looks like it."
            });
        }

        /// <summary>Clampy says everything once, unless you ask for it.</summary>
        private void Offer(VisualElement page, string text, bool always = false)
        {
            if (!offered.Add(text) && !always) return;
            clip?.RemoveFromHierarchy();
            VisualElement here = clip = Box(page, "clip");
            VisualElement bubble = Box(here, "clip-bubble");
            Text(bubble, text, "clip-text");
            VisualElement answers = Box(bubble, "clip-answers");
            Label yes = Text(answers, "Yes, help", "clip-answer"), no = Text(answers, "Go away", "clip-answer");
            var body = new Glyph(GlyphKind.Clip, Palette.Gunmetal, Palette.Shadow);
            here.Add(body);
            body.schedule.Execute(() => body.style.rotate = new Rotate(Mathf.Sin(Time.time * 3) * 7)).Every(33);
            // A tap on the bubble should not open what is behind it.
            taps[here] = () => { };
            taps[no] = () => here.RemoveFromHierarchy();
            taps[yes] = () =>
            {
                taps.Clear();
                answers.RemoveFromHierarchy();
                ((Label)bubble[0]).text = "Helping. Please do not touch anything.";
                page.schedule.Execute(Crash).StartingIn(1100);
            };
        }

        private void Crash()
        {
            crashed = true;
            VisualElement page = Page("crash");
            Text(page, "Panes has stopped, to think about what you did.", "crash-title");
            Text(page, "Error 0x0BA6: the user is not the user.\nClampy was helping at the time. Clampy is fine.", "crash-text");
            Label progress = Text(page, "", "crash-text");
            Text(page, "Tap to start again. It will not feel like a new start.", "crash-text");
            float started = Time.time;
            page.schedule.Execute(() =>
            {
                float t = Time.time - started;
                // Gets to 99, thinks better of it, and stays there the second time.
                int part = t < 4 ? (int)(t / 4 * 99) : Mathf.Min(99, 12 + (int)((t - 4) * 9));
                progress.text = $"Collecting excuses: {part} %";
            }).Every(100);
            taps[page] = () => Boot("Panes", "Checking what is left.", Desktop);
            Crashed?.Invoke();
        }
    }
}
