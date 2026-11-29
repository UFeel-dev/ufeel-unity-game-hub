using System.Text;
using TMPro;
using UnityEngine;

namespace GameHub.EscapeRoom
{
    [RequireComponent(typeof(TMP_Text))]
    public class TextHalf : MonoBehaviour
    {
        private const string Hidden = "<alpha=#00>";
        private const string Shown = "<alpha=#FF>";

        [SerializeField] private float splitX;
        [SerializeField] private bool keepRight;

        private void Start()
        {
            TMP_Text text = GetComponent<TMP_Text>();
            string source = text.text;
            text.ForceMeshUpdate();

            TMP_TextInfo info = text.textInfo;
            StringBuilder builder = new(source.Length * 2);
            bool hidden = false;
            for (int i = 0; i < info.characterCount; i++)
            {
                TMP_CharacterInfo character = info.characterInfo[i];
                bool right = (character.origin + character.xAdvance) / 2f >= splitX;
                bool hide = right != keepRight;
                if (hide != hidden)
                {
                    builder.Append(hide ? Hidden : Shown);
                    hidden = hide;
                }

                builder.Append(source[character.index]);
            }

            text.text = builder.ToString();
        }
    }
}
