using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

namespace UnityUtils.Runtime {
    public class UITabs : MonoBehaviour {

        public int currentTab;

        public GameObject[] tabs;
        public GameObject[] tabSelectorOutlines;

        public UnityEvent onTabChanged;

        virtual public void Start() {
            for (int i = 0; i < tabs.Length; i++) {
                tabs[i].SetActive(i == currentTab);

                if (tabSelectorOutlines != null && tabSelectorOutlines.Length > 0) {
#if UNITY_EDITOR
                    UnityEngine.Assertions.Assert.IsTrue(tabSelectorOutlines.Length == tabs.Length);
#endif
                    tabSelectorOutlines[i].SetActive(i == currentTab);
                }
            }
        }

        public void SetOrToggleTab(int t) {
            if (t == currentTab)
                tabs[currentTab].SetActive(!tabs[currentTab].activeSelf);
            else {
                tabs[currentTab].SetActive(false);
                currentTab = t;
                tabs[currentTab].SetActive(true);
            }

            onTabChanged?.Invoke();
        }

        public void SetTab(int t) {
            currentTab = t;
            for (int i = 0; i < tabs.Length; i++) {
                if (tabs[i].activeSelf != (i == currentTab))
                    tabs[i].SetActive(i == currentTab);

                if (tabSelectorOutlines != null && tabSelectorOutlines.Length > 0) {
                    tabSelectorOutlines[i].SetActive(i == currentTab);
                }
            }

            onTabChanged?.Invoke();
        }

        public void CycleTab(int i) {
            SetTab(Misc.IndexLoop(currentTab, i, tabs.Length - 1));
        }


    }
}
