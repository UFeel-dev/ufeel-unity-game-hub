using System;
using System.Collections.Generic;

namespace GameHub.Survivor
{
    public sealed class SurvivorDebugRow
    {
        private static readonly Func<bool> Always = () => true;

        private SurvivorDebugRow(string label, SurvivorDebugRowKind kind)
        {
            Label = label;
            Kind = kind;
        }

        public string Label { get; }

        public SurvivorDebugRowKind Kind { get; }

        public Func<string>? Value { get; private init; }

        public IReadOnlyList<SurvivorDebugButton> Buttons { get; private init; } = Array.Empty<SurvivorDebugButton>();

        public Func<bool>? Get { get; private init; }

        public Action<bool>? Set { get; private init; }

        public Func<string>? Current { get; private init; }

        public Func<int, string>? Adjust { get; private init; }

        public Func<bool> IsEnabled { get; private init; } = Always;

        public static SurvivorDebugRow Info(string label, Func<string> value)
        {
            return new SurvivorDebugRow(label, SurvivorDebugRowKind.Info) { Value = value };
        }

        public static SurvivorDebugRow Command(string label, Func<string> run, Func<string>? value = null, string button = "Run", Func<bool>? isEnabled = null)
        {
            return Actions(label, value, new SurvivorDebugButton(button, run, IsEnabled: isEnabled));
        }

        public static SurvivorDebugRow Resume(string label, Action action, string button = "Run")
        {
            return Actions(label, null, new SurvivorDebugButton(button, Resume: action));
        }

        public static SurvivorDebugRow Actions(string label, Func<string>? value, params SurvivorDebugButton[] buttons)
        {
            return new SurvivorDebugRow(label, SurvivorDebugRowKind.Buttons) { Value = value, Buttons = buttons };
        }

        public static SurvivorDebugRow Toggle(string label, Func<bool> get, Action<bool> set)
        {
            return new SurvivorDebugRow(label, SurvivorDebugRowKind.Toggle) { Get = get, Set = set };
        }

        public static SurvivorDebugRow Stepper(string label, Func<string> current, Func<int, string> adjust, Func<string>? value = null, Func<bool>? isEnabled = null)
        {
            return new SurvivorDebugRow(label, SurvivorDebugRowKind.Stepper)
            {
                Current = current,
                Adjust = adjust,
                Value = value,
                IsEnabled = isEnabled ?? Always,
            };
        }
    }
}
