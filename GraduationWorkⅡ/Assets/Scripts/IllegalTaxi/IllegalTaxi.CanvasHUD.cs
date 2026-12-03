using UnityEngine;
using UnityEngine.UI;
using TMPro;

namespace ShoryoumaTaxi
{
    public partial class IllegalTaxi
    {
        [Header("Canvas UI")]
        [SerializeField] bool useCanvasHUD = false;

        [Header("画面 Panel")]
        [SerializeField] GameObject titlePanel;
        [SerializeField] GameObject stageSelectPanel;
        [SerializeField] GameObject nameChangePanel;
        [SerializeField] GameObject CreditPanel;
        [SerializeField] GameObject gamePanel;
        [SerializeField] GameObject pausePanel;
        [SerializeField] GameObject resultPanel;
        [SerializeField] GameObject tutorialPanel;
        [SerializeField] GameObject bannerPanel;
        [SerializeField] GameObject bossPanel;

        [Header("ゲーム中の Text")]
        [SerializeField] TMP_Text stageNameText;
        [SerializeField] TMP_Text fareText;
        [SerializeField] TMP_Text waterText;
        [SerializeField] TMP_Text objectiveText;
        [SerializeField] TMP_Text riderText;
        [SerializeField] TMP_Text distanceText;
        [SerializeField] TMP_Text bossHpText;

        [Header("ゲーム中の Gauge（Image Type = Filled）")]
        [SerializeField] Image fareFill;
        [SerializeField] Image waterFill;
        [SerializeField] Image bossHpFill;

        [Header("研修・バナー Text")]
        [SerializeField] TMP_Text tutorialHeaderText;
        [SerializeField] TMP_Text tutorialBodyText;
        [SerializeField] TMP_Text bannerMainText;
        [SerializeField] TMP_Text bannerSubText;

        [Header("タイトル・リザルト Text")]
        [SerializeField] TMP_Text resultStageText;
        [SerializeField] TMP_Text resultTitleText;
        [SerializeField] TMP_Text resultBodyText;
        [SerializeField] TMP_Text resultStatsText;

        [Header("タイトル画面のステージ選択ボタン")]
        [SerializeField] Button[] stageButtons = new Button[4];

        [Header("画面遷移ボタン")]
        [SerializeField] Button startButton;              
        [SerializeField] Button stageSelectBackButton;
        [SerializeField] Button companyNameButton;
        [SerializeField] Button nameChangeBackButton;
        [SerializeField] Button creditButton;
        [SerializeField] Button creditBackButton;    
        [SerializeField] Button resumeButton;
        [SerializeField] Button pauseRetryButton;
        [SerializeField] Button pauseToTitleButton;
        [SerializeField] Button nextStageButton;
        [SerializeField] Button retryButton;
        [SerializeField] Button resultToTitleButton;

        [Header("社名変更欄")]
        [SerializeField] TMP_InputField companyNameInput;


        bool CanvasHUDActive => useCanvasHUD && titlePanel != null;

        bool canvasButtonsBound;

        void OnEnable()
        {
            if (canvasButtonsBound) return;
            canvasButtonsBound = true;

            if (stageButtons != null)
            {
                for (int i = 0; i < stageButtons.Length; i++)
                {
                    int stageNo = i + 1;

                    if (stageButtons[i] == null)
                        continue;

                    stageButtons[i].onClick.AddListener(
                        () => BeginStage(stageNo)
                    );
                }
            }

            Bind(startButton, OpenStageSelect);

            // V43標準
            Bind(companyNameButton, OpenNameMenu);


            Bind(nameChangeBackButton, BackToTitle);
            Bind(stageSelectBackButton, BackToTitle);

            Bind(creditButton, OpenCredit);
            Bind(creditBackButton, BackToTitle);

            Bind(resumeButton, Resume);

            // V43標準
            Bind(pauseRetryButton, Retry);

            Bind(pauseToTitleButton, ToTitle);

            Bind(nextStageButton,
                () => BeginStage(st.no + 1));

            Bind(retryButton, Retry);

            Bind(resultToTitleButton, ToTitle);
        }

        void OpenStageSelect()
        {
            mode = Mode.StageSelect;
        }

        public void ConfirmCompanyName()
        {
            if(companyNameInput != null)
                nameDraft = companyNameInput.text;

            CloseName(true);
        }

        public void CancelCompanyName()
        {
            CloseName(false);
        }

        void OpenCredit()
        {
            mode = Mode.Credit;
        }

        void BackToTitle()
        {
            mode = Mode.Title;
        }

        static void Bind(Button button, UnityEngine.Events.UnityAction action)
        {
            if (button != null)
                button.onClick.AddListener(action);
        }
        
        void RefreshCanvasHUD()
        {
            bool isTitle       = mode == Mode.Title;
            bool isStageSelect = mode == Mode.StageSelect;
            bool isName = mode == Mode.Name;

            /*if(isName && companyNameInput.text == "")
            {
                companyNameInput.text = nameDraft;
            }
            if(isName && companyNameInput != null)
            {
                if(companyNameInput.text != nameDraft)
                    companyNameInput.text = nameDraft;
            }*/

            bool isCredit      = mode == Mode.Credit;
            bool isPlay        = mode == Mode.Play;
            bool isPause       = mode == Mode.Pause;
            bool isResult      = mode == Mode.Result;

            SetPanel(titlePanel,       isTitle);
            SetPanel(stageSelectPanel, isStageSelect);
            SetPanel(nameChangePanel,  isName);
            SetPanel(CreditPanel,      isCredit);

            SetPanel(gamePanel,   isPlay || isPause);
            SetPanel(pausePanel,  isPause);
            SetPanel(resultPanel, isResult);

            bool tutorialOn =
                isPlay &&
                tipCur != null &&
                st != null &&
                st.tutorial;

            SetPanel(tutorialPanel, tutorialOn);

            bool bannerOn =
                (isPlay || isPause) &&
                bannerT > 0;

            SetPanel(bannerPanel, bannerOn);

            bool bossOn =
                isPlay &&
                st != null &&
                st.boss &&
                B != null;

            SetPanel(bossPanel, bossOn);

            if (isTitle || st == null)
                return;

            // ステージ名
            SetText(stageNameText, $"STAGE {st.no}　{st.name}");

            // 売上
            SetText(fareText, $"売上　{fare} / {st.goal}文");
            SetFill(fareFill, st.goal > 0 ? (float)fare / st.goal : 0);

            // 水分
            SetText(waterText, $"水分　{Mathf.RoundToInt(water)}%");
            SetFill(waterFill, water / 100f);

            // 現在の目的
            bool outP = phase == "out";
            int toEnd = Mathf.Max(0, Mathf.RoundToInt((END - y) / 10));
            int toHell = Mathf.Max(0, Mathf.RoundToInt((y - START) / 10));

            string objective = st.boss
                ? $"大警部を塩で祓え！　地獄の門まで あと{toHell}丈"
                : outP
                    ? (riders.Count > 0
                        ? $"現世の門へ　あと{toEnd}丈"
                        : "罪人の魂を乗せて、現世の門へ")
                    : phase == "alarm"
                        ? "運賃をもらった！"
                        : $"大警部から逃げろ！　地獄の門まで あと{toHell}丈";

            SetText(objectiveText, objective);

            // 乗せた魂と運賃の見込み
            if (outP)
            {
                int[] count = new int[3];
                foreach (int rare in riders)
                    if (rare >= 0 && rare < count.Length) count[rare]++;

                int estimate = count[0] * 10 + count[1] * 20 + count[2] * 30;

                string seat = riders.Count == 0
                    ? "まだ誰も乗っていない"
                    : $"白×{count[0]}　黄×{count[1]}　紫×{count[2]}　運賃見込み {estimate}文";

                SetText(riderText, seat);
            }
            else
            {
                SetText(riderText, "");
            }

            // 道のり
            string distance = outP
                ? $"現世の門まで あと{toEnd}丈"
                : $"地獄の門まで あと{toHell}丈";

            if (phase == "back" && !st.boss && bossM != null && bossM.root.activeSelf)
            {
                float gap = Mathf.Max(0, (bossY - y) / 10);
                distance += $"\n大警部まで {gap:0.0}丈";
                if (charm) distance += "　お守りあり";
            }

            SetText(distanceText, distance);

            // ステージ4：大警部の体力
            if (bossOn)
            {
                SetText(
                    bossHpText,
                    "大警部" +
                    (B.shield ? "（護衛が塩をはじく）" :
                    B.stunT > 0 ? "（ひるんでいる！）" : "")
                );

                SetFill(
                    bossHpFill,
                    bossHpMax > 0 ? (float)bossHp / bossHpMax : 0
                );
            }

            // 研修の説明
            if (tutorialOn)
            {
                SetText(
                    tutorialHeaderText,
                    "運転手" +
                    (string.IsNullOrEmpty(tipCur.step) ? "" : "　" + tipCur.step)
                );

                SetText(tutorialBodyText, tipCur.html);
            }

            // バナー
            if (bannerOn)
            {
                SetText(bannerMainText, bannerMain);
                SetText(bannerSubText, bannerSub);
            }

            // リザルト
            if (isResult)
            {
                SetText(resultStageText, $"ステージ{st.no}　{st.name}");
                SetText(resultTitleText, resultTitle);
                SetText(resultBodyText, resultText);

                string stats = st.boss
                    ? $"大警部に与えた傷 {Mathf.RoundToInt((1 - bossHp / (float)bossHpMax) * 100)}%　祓った警察 {kills}体　吹っ飛ばした {rams}回"
                    : $"売上 {fare}文　目標 {st.goal}文　運んだ魂 {delivered}人　落とした運賃 {lost}文";

                SetText(resultStatsText, stats);

                if (nextStageButton != null)
                    nextStageButton.gameObject.SetActive(resultOk && st.no < 4);
            }
        }

        static void SetPanel(GameObject panel, bool active)
        {
            if (panel != null && panel.activeSelf != active)
                panel.SetActive(active);
        }

        static void SetText(TMP_Text target, string value)
        {
            if (target != null)
                target.text = value;
        }

        static void SetFill(Image target, float value)
        {
            if (target != null)
                target.fillAmount = Mathf.Clamp01(value);
        }
    }
}
