using UnityEngine;
using UnityEngine.UI;

namespace IdleGame.UI
{
    public class ArmyStatRowUI : MonoBehaviour
    {
        [SerializeField] Text labelText;
        [SerializeField] Text valueText;

        public void Bind(Text label, Text value)
        {
            labelText = label;
            valueText = value;
        }

        public void Set(string label, string value)
        {
            if (labelText != null)
                labelText.text = label;

            if (valueText != null)
                valueText.text = value;
        }
    }
}
