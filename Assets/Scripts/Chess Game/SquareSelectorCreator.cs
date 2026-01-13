using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SquareSelectorCreator : MonoBehaviour
{
	[SerializeField] private Material freeSquareMaterial;
	[SerializeField] private Material enemySquareMaterial;
	[SerializeField] private Material lastMoveMaterial;
    [SerializeField] private Material thisPieceMaterial;

    [SerializeField] private GameObject selectorPrefab;

	private List<GameObject> instantiatedSelectors = new List<GameObject>();

	public void ShowSelection(Dictionary<Vector3, int> squareData)
	{
		ClearSelection();
		foreach (var data in squareData)
		{
			GameObject selector = Instantiate(selectorPrefab, data.Key, Quaternion.identity);
			instantiatedSelectors.Add(selector);
			foreach (var setter in selector.GetComponentsInChildren<MaterialSetter>())
			{
                if (data.Value == 0)
                    setter.SetSingleMaterial(freeSquareMaterial);
                else if (data.Value == 1)
                    setter.SetSingleMaterial(enemySquareMaterial);
                else
                    setter.SetSingleMaterial(thisPieceMaterial);
                //setter.SetSingleMaterial(data.Value ? enemySquareMaterial : freeSquareMaterial);
            }
        }
	}

	public void ClearSelection()
	{
		for (int i = 0; i < instantiatedSelectors.Count; i++)
		{
			Destroy(instantiatedSelectors[i]);
		}
	}

	public void HighlightLastMove(List<Vector3> squareData)
    {
		ClearSelection();
		foreach (var data in squareData)
		{
			GameObject selector = Instantiate(selectorPrefab, data, Quaternion.identity);
			instantiatedSelectors.Add(selector);
			foreach (var setter in selector.GetComponentsInChildren<MaterialSetter>())
			{
				setter.SetSingleMaterial(lastMoveMaterial);
			}
		}
	}
}