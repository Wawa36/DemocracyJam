using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class EndScreenFill : MonoBehaviour
{
	[SerializeField]
	Image[] m_hisArray;

	[SerializeField]
	Image[] m_herArray;

	[SerializeField]
	TMP_Text m_hisTimes;

	[SerializeField]
	TMP_Text m_herTimes;

	[SerializeField]
	Color m_pink;

	public void FillScreen(List<Post> history, Dictionary<PostTag, float> times)
	{
		m_hisTimes.text = times[PostTag.Her] + "s";
		m_herTimes.text = times[PostTag.His] + "s";

		int j = 0;
		for (int i = 0; j < 10 && i < history.Count; i++)
		{
			if (history[i].tag == PostTag.Her)
			{
				m_herArray[i].color = m_pink;
				m_herArray[i].transform.GetChild(0).gameObject.SetActive(history[i].Liked);
				j++;
			}
			else if (history[i].tag == PostTag.His)
			{
				m_hisArray[i].color = m_pink;
				m_hisArray[i].transform.GetChild(0).gameObject.SetActive(history[i].Liked);
				j++;
			}
		}
	}
}
