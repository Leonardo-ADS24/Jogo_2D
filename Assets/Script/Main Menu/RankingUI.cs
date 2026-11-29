using System.Text;
using TMPro;
using UnityEngine;

public class RankingUI : MonoBehaviour
{
    [SerializeField]
    private TMP_Text _listText;

    public void Refresh()
    {
        var entries = RankingManager.Load();
        var builder = new StringBuilder();

        for (int i = 0; i < RankingManager.MaxEntries; i++)
        {
            string line;

            if (i < entries.Count)
            {
                line = $"{i + 1}.<pos=12%>{entries[i].Name}<pos=70%>{entries[i].Score}";
            }
            else
            {
                line = $"{i + 1}.<pos=12%>---<pos=70%>0";
            }

            if (i == GameSession.LastRankPosition)
            {
                line = $"<color=#F2C94C>{line}</color>";    // destaca o recorde recém-feito
            }

            builder.AppendLine(line);
        }

        _listText.text = builder.ToString();
    }
}