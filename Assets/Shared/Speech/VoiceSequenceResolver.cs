using System.Collections.Generic;

namespace GameHub.Speech
{
    /// <summary>Turns the commands of each utterance into actions: one command, or one combo.</summary>
    public sealed class VoiceSequenceResolver
    {
        private readonly List<VoiceCombo> combos = new();
        private float heldUntil;

        public VoiceSequenceResolver(float graceSeconds)
        {
            GraceSeconds = graceSeconds;
        }

        public float GraceSeconds { get; set; }

        /// <summary>Gets the command waiting for the second command of a combo.</summary>
        public string? Held { get; private set; }

        /// <summary>Sets the combos that can be cast now.</summary>
        public void SetCombos(IEnumerable<VoiceCombo> available)
        {
            combos.Clear();
            combos.AddRange(available);
        }

        public void Submit(IReadOnlyList<VoiceHit> hits, float now, ICollection<string> actions)
        {
            if (hits.Count == 0)
                return;

            for (int i = 0; i < hits.Count; i++)
            {
                for (int j = i + 1; j < hits.Count; j++)
                {
                    VoiceCombo? together = Find(hits[i].CommandId, hits[j].CommandId);
                    if (together == null)
                        continue;

                    Release(actions);
                    actions.Add(together.Id);
                    return;
                }
            }

            string command = hits[0].CommandId;
            if (Held != null)
            {
                VoiceCombo? sequence = Find(Held, command);
                if (sequence != null)
                {
                    Held = null;
                    actions.Add(sequence.Id);
                    return;
                }

                Release(actions);
            }

            if (StartsCombo(command) && GraceSeconds > 0f)
            {
                Held = command;
                heldUntil = now + GraceSeconds;
                return;
            }

            actions.Add(command);
        }

        public void Tick(float now, ICollection<string> actions)
        {
            if (Held != null && now >= heldUntil)
                Release(actions);
        }

        public void Clear()
        {
            Held = null;
        }

        private void Release(ICollection<string> actions)
        {
            if (Held == null)
                return;

            actions.Add(Held);
            Held = null;
        }

        private VoiceCombo? Find(string one, string other)
        {
            foreach (VoiceCombo combo in combos)
            {
                if (combo.Joins(one, other))
                    return combo;
            }

            return null;
        }

        private bool StartsCombo(string command)
        {
            foreach (VoiceCombo combo in combos)
            {
                if (combo.First == command)
                    return true;
            }

            return false;
        }
    }
}
