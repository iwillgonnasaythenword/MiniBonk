using MiniBonk.UI;
using UnityEditor;
using UnityEngine;
using UnityEngine.UI;

namespace MiniBonk.EditorTools
{
    public static class MiniBonkBuilderUIBinder
    {
        public static void BindSerializedHUD(
            GameHUD hud,
            GameObject mainPanel, GameObject hudPanel, GameObject pausePanel, GameObject levelUpPanel, GameObject victoryPanel, GameObject gameOverPanel,
            Image hpFill, Text hpTxt, Image xpFill, Text lvlTxt, Text timerTxt, Text statsTxt, Image dashFill,
            Text upgradesSummaryTxt,
            GameObject bossBarRoot, Image bossHpFill, Text bossNameTxt,
            GameObject bossBannerRoot, Text bossBannerTxt,
            Text mainMenuBestTxt, Text vicSummary, Text goSummary, RectTransform mmRt,
            Button startBtn, Button resumeBtn, Button muteBtn, Text muteBtnTxt, Button menuBtn, Button vicRestart, Button goRestart,
            Button[] cardBtns, Text[] cardTitles, Text[] cardDescs)
        {
            SerializedObject so = new SerializedObject(hud);
            so.FindProperty("mainMenuPanel").objectReferenceValue = mainPanel;
            so.FindProperty("hudPanel").objectReferenceValue = hudPanel;
            so.FindProperty("pausePanel").objectReferenceValue = pausePanel;
            so.FindProperty("levelUpPanel").objectReferenceValue = levelUpPanel;
            so.FindProperty("victoryPanel").objectReferenceValue = victoryPanel;
            so.FindProperty("gameOverPanel").objectReferenceValue = gameOverPanel;
            so.FindProperty("hpFill").objectReferenceValue = hpFill;
            so.FindProperty("hpText").objectReferenceValue = hpTxt;
            so.FindProperty("xpFill").objectReferenceValue = xpFill;
            so.FindProperty("levelText").objectReferenceValue = lvlTxt;
            so.FindProperty("timerText").objectReferenceValue = timerTxt;
            so.FindProperty("statsText").objectReferenceValue = statsTxt;
            so.FindProperty("dashFill").objectReferenceValue = dashFill;
            so.FindProperty("upgradesSummaryText").objectReferenceValue = upgradesSummaryTxt;
            so.FindProperty("bossBarRoot").objectReferenceValue = bossBarRoot;
            so.FindProperty("bossHpFill").objectReferenceValue = bossHpFill;
            so.FindProperty("bossNameText").objectReferenceValue = bossNameTxt;
            so.FindProperty("bossBannerRoot").objectReferenceValue = bossBannerRoot;
            so.FindProperty("bossBannerText").objectReferenceValue = bossBannerTxt;
            so.FindProperty("mainMenuBestText").objectReferenceValue = mainMenuBestTxt;
            so.FindProperty("victorySummaryText").objectReferenceValue = vicSummary;
            so.FindProperty("gameOverSummaryText").objectReferenceValue = goSummary;
            so.FindProperty("minimapRoot").objectReferenceValue = mmRt;
            so.FindProperty("startButton").objectReferenceValue = startBtn;
            so.FindProperty("resumeButton").objectReferenceValue = resumeBtn;
            so.FindProperty("muteButton").objectReferenceValue = muteBtn;
            so.FindProperty("muteButtonText").objectReferenceValue = muteBtnTxt;
            so.FindProperty("pauseMenuButton").objectReferenceValue = menuBtn;
            so.FindProperty("victoryRestartButton").objectReferenceValue = vicRestart;
            so.FindProperty("gameOverRestartButton").objectReferenceValue = goRestart;

            SerializedProperty btnArr = so.FindProperty("upgradeButtons");
            SerializedProperty titleArr = so.FindProperty("upgradeTitles");
            SerializedProperty descArr = so.FindProperty("upgradeDescriptions");
            for (int i = 0; i < 3; i++)
            {
                btnArr.GetArrayElementAtIndex(i).objectReferenceValue = cardBtns[i];
                titleArr.GetArrayElementAtIndex(i).objectReferenceValue = cardTitles[i];
                descArr.GetArrayElementAtIndex(i).objectReferenceValue = cardDescs[i];
            }
            so.ApplyModifiedProperties();
        }
    }
}
