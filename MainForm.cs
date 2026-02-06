using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Linq;
using System.Windows.Forms;

namespace MachineVisionDiag
{
    public class MainForm : Form
    {
        // ─── 颜色常量 ───
        static readonly Color CLR_HEADER_BG     = Color.FromArgb(44, 62, 80);
        static readonly Color CLR_PRIMARY        = Color.FromArgb(33, 150, 243);
        static readonly Color CLR_SUCCESS        = Color.FromArgb(39, 174, 96);
        static readonly Color CLR_WARNING_BG     = Color.FromArgb(255, 243, 205);
        static readonly Color CLR_WARNING_BORDER = Color.FromArgb(255, 193, 7);
        static readonly Color CLR_ERROR_BG       = Color.FromArgb(248, 215, 218);
        static readonly Color CLR_ERROR_BORDER   = Color.FromArgb(220, 53, 69);
        static readonly Color CLR_SIDEBAR_BG     = Color.White;
        static readonly Color CLR_CONTENT_BG     = Color.White;
        static readonly Color CLR_ACTIVE_BG      = Color.FromArgb(227, 242, 253);
        static readonly Color CLR_CARD_BG        = Color.FromArgb(248, 249, 250);
        static readonly Color CLR_STATUS_BG      = Color.FromArgb(232, 245, 233);
        static readonly Color CLR_STATUS_BORDER  = Color.FromArgb(76, 175, 80);
        static readonly Color CLR_BADGE          = Color.FromArgb(255, 152, 0);

        // ─── 字段 ───
        private int _currentStep = 1;
        private const int TOTAL_STEPS = 9;
        private string _installMode = "eyeInHand"; // 默认选项

        // ─── 控件 ───
        private Panel _headerPanel = null!;
        private Panel _sidebarPanel = null!;
        private Panel _contentPanel = null!;
        private Panel _contentHeaderPanel = null!;
        private Panel _contentBodyPanel = null!;
        private Panel _contentFooterPanel = null!;
        private Label _titleLabel = null!;
        private Label _subtitleLabel = null!;
        private Label _progressLabel = null!;
        private ProgressBar _progressBar = null!;
        private Button _btnPrev = null!;
        private Button _btnNext = null!;
        private Button _btnStart = null!;
        private List<StepItem> _stepItems = new();

        // ─── 步骤数据 ───
        private readonly (string Title, string Subtitle, string[] StepNames, string[] StepDescs)[] _stepsInfo =
        {
            ("", "", new string[0], new string[0]), // placeholder index 0
        };

        private static readonly string[] StepTitles = {
            "", // 0
            "步骤 1：系统准备",
            "步骤 2：标定板放置",
            "步骤 3：静态检测",
            "步骤 4：运动机构通讯测试",
            "步骤 5：运动机构示教",
            "步骤 6：九点标定",
            "步骤 7：动态测试",
            "步骤 8：旋转标定",
            "步骤 9：诊断报告",
        };

        private static readonly string[] StepSubtitles = {
            "",
            "请按照指引完成设备连接检查，确保所有硬件正常工作",
            "请按照图示正确放置标定板，系统将自动识别标定板特征",
            "系统正在进行成像质量诊断，请稍候...",
            "验证运动机构控制器通讯稳定性和响应时间",
            "请按照指引完成运动机构示教点设置",
            "系统正在执行九点标定并验证精度",
            "执行\"米\"字形与\"5×5等距点阵\"路径测试，评估动态精度",
            "系统正在执行旋转中心标定并验证精度",
            "诊断完成！以下是视觉系统健康报告",
        };

        private static readonly string[] SidebarNames = {
            "系统准备", "标定板放置", "静态检测", "运动机构通讯测试",
            "运动机构示教", "九点标定", "动态测试", "旋转标定", "诊断报告"
        };

        private static readonly string[] SidebarDescs = {
            "检查设备连接状态", "正确放置标定板", "成像质量诊断", "验证通讯稳定性",
            "设置运动路径", "手眼标定精度验证", "米字+5×5点阵", "旋转中心标定验证", "查看诊断结果"
        };

        // ────────────────────────────────────────────────────────────
        //  构 造
        // ────────────────────────────────────────────────────────────
        public MainForm()
        {
            InitForm();
            BuildLayout();
            ShowStep(1);
        }

        private void InitForm()
        {
            Text = "机器视觉智能诊断系统 - 向导式操作 v1.0";
            Size = new Size(1400, 820);
            MinimumSize = new Size(1100, 700);
            StartPosition = FormStartPosition.CenterScreen;
            BackColor = CLR_CONTENT_BG;
            Font = new Font("Microsoft YaHei", 9.5f, FontStyle.Regular);
            DoubleBuffered = true;
        }

        // ────────────────────────────────────────────────────────────
        //  布 局
        // ────────────────────────────────────────────────────────────
        private void BuildLayout()
        {
            // ═══ 顶部标题栏 ═══
            _headerPanel = new Panel
            {
                Dock = DockStyle.Top, Height = 60, BackColor = CLR_HEADER_BG
            };
            var headerIcon = new Label
            {
                Text = "📷", Font = new Font("Segoe UI Emoji", 16), ForeColor = Color.White,
                BackColor = CLR_PRIMARY, Size = new Size(40, 40),
                TextAlign = ContentAlignment.MiddleCenter, Location = new Point(20, 10)
            };
            headerIcon.Region = CreateRoundRegion(headerIcon.Size, 8);
            var headerTitle = new Label
            {
                Text = "视觉标定流程标准化及诊断系统 v1.0",
                Font = new Font("Microsoft YaHei", 15, FontStyle.Regular),
                ForeColor = Color.White, AutoSize = true, Location = new Point(70, 16)
            };
            var headerStatus = new Label
            {
                Text = "  系统已就绪  ", Font = new Font("Microsoft YaHei", 9),
                ForeColor = Color.White, BackColor = CLR_SUCCESS, AutoSize = true,
                TextAlign = ContentAlignment.MiddleCenter, Padding = new Padding(10, 4, 10, 4)
            };
            headerStatus.Location = new Point(_headerPanel.Width - 160, 16);
            headerStatus.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            _headerPanel.Controls.AddRange(new Control[] { headerIcon, headerTitle, headerStatus });
            Controls.Add(_headerPanel);

            // ═══ 左侧步骤侧栏 ═══
            _sidebarPanel = new Panel
            {
                Dock = DockStyle.Left, Width = 280, BackColor = CLR_SIDEBAR_BG,
                Padding = new Padding(10, 10, 10, 10), AutoScroll = true
            };
            for (int i = 0; i < 9; i++)
            {
                var item = new StepItem(i + 1, SidebarNames[i], SidebarDescs[i]);
                item.Location = new Point(10, 10 + i * 60);
                item.Click += (s, e) => ShowStep(((StepItem)s!).StepNumber);
                _sidebarPanel.Controls.Add(item);
                _stepItems.Add(item);
            }
            Controls.Add(_sidebarPanel);

            // ═══ 右侧内容区 ═══
            _contentPanel = new Panel
            {
                Dock = DockStyle.Fill, BackColor = CLR_CONTENT_BG
            };

            // ── 内容 Header ──
            _contentHeaderPanel = new Panel
            {
                Dock = DockStyle.Top, Height = 90, BackColor = Color.White, Padding = new Padding(30, 15, 30, 10)
            };
            _titleLabel = new Label
            {
                Font = new Font("Microsoft YaHei", 16, FontStyle.Bold),
                ForeColor = Color.FromArgb(51, 51, 51), AutoSize = true, Location = new Point(30, 15)
            };
            _subtitleLabel = new Label
            {
                Font = new Font("Microsoft YaHei", 10),
                ForeColor = Color.FromArgb(102, 102, 102), AutoSize = true, MaximumSize = new Size(900, 0),
                Location = new Point(30, 52)
            };
            _contentHeaderPanel.Controls.AddRange(new Control[] { _titleLabel, _subtitleLabel });
            // 底部分割线
            var headerLine = new Panel { Dock = DockStyle.Bottom, Height = 1, BackColor = Color.FromArgb(224, 224, 224) };
            _contentHeaderPanel.Controls.Add(headerLine);

            // ── 内容 Body（可滚动） ──
            _contentBodyPanel = new Panel
            {
                Dock = DockStyle.Fill, AutoScroll = true, BackColor = Color.White,
                Padding = new Padding(30, 20, 30, 20)
            };

            // ── 内容 Footer ──
            _contentFooterPanel = new Panel
            {
                Dock = DockStyle.Bottom, Height = 70, BackColor = Color.FromArgb(250, 250, 250),
                Padding = new Padding(30, 10, 30, 10)
            };
            var footerLine = new Panel { Dock = DockStyle.Top, Height = 1, BackColor = Color.FromArgb(224, 224, 224) };
            _contentFooterPanel.Controls.Add(footerLine);

            _progressLabel = new Label
            {
                Text = "总进度：步骤 1/9", Font = new Font("Microsoft YaHei", 9),
                ForeColor = Color.FromArgb(102, 102, 102), AutoSize = true, Location = new Point(30, 15)
            };
            _progressBar = new ProgressBar
            {
                Location = new Point(30, 40), Size = new Size(200, 8), Maximum = 100, Style = ProgressBarStyle.Continuous
            };
            _btnPrev = CreateStyledButton("← 上一步", Color.White, Color.FromArgb(102, 102, 102));
            _btnPrev.Click += (s, e) => PreviousStep();
            _btnNext = CreateStyledButton("下一步 →", CLR_PRIMARY, Color.White);
            _btnNext.Click += (s, e) => NextStep();
            _btnStart = CreateStyledButton("🚀 开始标定", CLR_SUCCESS, Color.White);
            _btnStart.Click += (s, e) => StartDiagnosis();
            _btnStart.Visible = false;

            _btnNext.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            _btnPrev.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            _btnStart.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            _btnPrev.Location = new Point(_contentFooterPanel.Width - 320, 18);
            _btnNext.Location = new Point(_contentFooterPanel.Width - 170, 18);
            _btnStart.Location = new Point(_contentFooterPanel.Width - 170, 18);

            _contentFooterPanel.Controls.AddRange(new Control[] { _progressLabel, _progressBar, _btnPrev, _btnNext, _btnStart });

            _contentPanel.Controls.Add(_contentBodyPanel);
            _contentPanel.Controls.Add(_contentHeaderPanel);
            _contentPanel.Controls.Add(_contentFooterPanel);
            Controls.Add(_contentPanel);
        }

        // ────────────────────────────────────────────────────────────
        //  导 航 逻 辑
        // ────────────────────────────────────────────────────────────
        private void ShowStep(int step)
        {
            _currentStep = step;
            // 更新侧栏
            for (int i = 0; i < _stepItems.Count; i++)
            {
                _stepItems[i].SetState(
                    i + 1 == step ? StepState.Active :
                    i + 1 < step ? StepState.Completed : StepState.Default
                );
            }

            // 更新标题
            string badgeSuffix = step < 9 ? "  [必需]" : "";
            _titleLabel.Text = StepTitles[step] + badgeSuffix;
            _subtitleLabel.Text = StepSubtitles[step];

            // 更新进度
            int progress = (int)((step / (float)TOTAL_STEPS) * 100);
            _progressBar.Value = progress;
            _progressLabel.Text = $"总进度：步骤 {step}/{TOTAL_STEPS}";

            // 更新按钮
            _btnPrev.Enabled = step > 1;
            if (step == 5)
            {
                _btnNext.Visible = false;
                _btnStart.Visible = true;
            }
            else if (step == 9)
            {
                _btnNext.Text = "✅ 完成";
                _btnNext.Visible = true;
                _btnStart.Visible = false;
            }
            else
            {
                _btnNext.Text = "下一步 →";
                _btnNext.Visible = true;
                _btnStart.Visible = false;
            }

            // 渲染内容
            RenderStepContent(step);
        }

        private void NextStep()
        {
            if (_currentStep < TOTAL_STEPS) ShowStep(_currentStep + 1);
            else MessageBox.Show("诊断流程已完成！报告已生成。", "完成", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void PreviousStep()
        {
            if (_currentStep > 1) ShowStep(_currentStep - 1);
        }

        private void StartDiagnosis()
        {
            if (MessageBox.Show("确认已完成所有准备工作，开始执行标定流程？", "确认",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                ShowStep(6);
        }

        // ────────────────────────────────────────────────────────────
        //  渲 染 各 步 骤 内 容
        // ────────────────────────────────────────────────────────────
        private void RenderStepContent(int step)
        {
            _contentBodyPanel.SuspendLayout();
            _contentBodyPanel.Controls.Clear();

            var container = new FlowLayoutPanel
            {
                FlowDirection = FlowDirection.TopDown,
                WrapContents = false,
                AutoSize = true,
                AutoScroll = false,
                Dock = DockStyle.Top,
                Padding = new Padding(0),
            };
            container.Width = _contentBodyPanel.ClientSize.Width - 60;
            _contentBodyPanel.Resize += (s, e) =>
            {
                container.Width = _contentBodyPanel.ClientSize.Width - 60;
                foreach (Control c in container.Controls)
                    c.Width = container.Width - 10;
            };

            switch (step)
            {
                case 1: BuildStep1(container); break;
                case 2: BuildStep2(container); break;
                case 3: BuildStep3(container); break;
                case 4: BuildStep4(container); break;
                case 5: BuildStep5(container); break;
                case 6: BuildStep6(container); break;
                case 7: BuildStep7(container); break;
                case 8: BuildStep8(container); break;
                case 9: BuildStep9(container); break;
            }

            _contentBodyPanel.Controls.Add(container);
            _contentBodyPanel.ResumeLayout();
            _contentBodyPanel.AutoScrollPosition = new Point(0, 0);
        }

        // ═════════════════════  Step 1：系统准备  ═════════════════════
        private void BuildStep1(FlowLayoutPanel parent)
        {
            // 卡片1：检查相机连接
            var card1 = CreateCard("1  检查相机连接", parent.Width - 10);
            AddLabel(card1, "请确认工业相机已正确连接并能够获取实时图像。系统将自动检测相机型号和参数。");
            AddStatusPanel(card1, new[] {
                ("相机型号：", "Basler acA2440-35um"),
                ("连接状态：", "已连接 ✓"),
                ("当前分辨率：", "2448 × 2048"),
            });
            parent.Controls.Add(card1);

            // 卡片2：环境准备
            var card2 = CreateCard("2  环境准备", parent.Width - 10);
            AddBulletList(card2, new[] {
                "工作区域已清理，无遮挡物",
                "光照稳定：建议关闭会造成干扰的外部光源",
                "标定板：圆形阵列标定板",
                "安全防护装置就位",
            });
            parent.Controls.Add(card2);
        }

        // ═════════════════════  Step 2：标定板放置  ═════════════════════
        private void BuildStep2(FlowLayoutPanel parent)
        {
            var card = CreateCard("📋  标定板放置指引", parent.Width - 10);
            AddLabel(card, "将圆形阵列标定板放在视野中央，保持平整、完全可见。");

            // 占位示意
            var placeholder = new Panel
            {
                Size = new Size(300, 120), BackColor = Color.FromArgb(240, 240, 240),
                Margin = new Padding(80, 15, 0, 15)
            };
            var phLabel = new Label
            {
                Text = "📋\n标定板正确放置示意图", TextAlign = ContentAlignment.MiddleCenter,
                Dock = DockStyle.Fill, ForeColor = Color.Gray, Font = new Font("Microsoft YaHei", 10)
            };
            placeholder.Controls.Add(phLabel);
            card.Controls.Add(placeholder);

            AddLabel(card, "请逐项确认：", true);
            AddCheckList(card, new[] {
                "标定板平行于相机成像平面",
                "标定板完全在相机视野内",
                "标定板表面清洁无反光",
                "光照均匀，角点清晰可见",
            });
            parent.Controls.Add(card);
        }

        // ═════════════════════  Step 3：静态检测  ═════════════════════
        private void BuildStep3(FlowLayoutPanel parent)
        {
            var card1 = CreateCard("🔍  静态成像质量检测  ⏳", parent.Width - 10);
            AddLabel(card1, "系统自动完成：安装基准、清晰度、曝光与噪声、稳定性等检测。");
            parent.Controls.Add(card1);

            var card2 = CreateCard("📈  检测结果（正常）", parent.Width - 10);
            AddGridResults(card2, new[] {
                ("垂直度偏差：", "0.6° ✓", "标准 < 1°"),
                ("MTF@50lp/mm：", "0.82 ✓", "标准 > 0.7"),
                ("信噪比(SNR)：", "45.6 dB ✓", "标准 > 40 dB"),
                ("边缘锐度：", "1.85 px ✓", "参考 > 1.5 px"),
            });
            AddStatusPanel(card2, new[] {
                ("✓ 安装姿态：", "垂直度偏差 0.6°，相机安装位置准确"),
                ("✓ 图像清晰度：", "MTF值 0.82，镜头对焦良好"),
                ("✓ 信噪比：", "45.6 dB，成像质量优秀"),
                ("✓ 边缘锐度：", "1.85 px，图像细节清晰"),
            });
            AddLabel(card2, "结论：静态成像质量检测全部通过，系统硬件状态良好！", true);
            parent.Controls.Add(card2);
        }

        // ═════════════════════  Step 4：通讯测试  ═════════════════════
        private void BuildStep4(FlowLayoutPanel parent)
        {
            var card1 = CreateCard("🤖  通讯测试  ⏳", parent.Width - 10);
            AddStatusPanel(card1, new[] {
                ("TCP/IP连接：", "已完成 ✓"),
                ("响应时间：", "已完成 ✓"),
                ("数据完整性：", "已完成 ✓"),
                ("稳定性（100次）：", "已完成 ✓"),
            });
            parent.Controls.Add(card1);

            var card2 = CreateCard("📊  测试结果", parent.Width - 10);
            AddGridResults(card2, new[] {
                ("平均响应：", "2.3 ms", ""),
                ("最大响应：", "3.8 ms", ""),
                ("丢包率：", "0.0%", ""),
                ("稳定性：", "优秀", ""),
            });
            parent.Controls.Add(card2);
        }

        // ═════════════════════  Step 5：运动机构示教  ═════════════════════
        private void BuildStep5(FlowLayoutPanel parent)
        {
            // ── 安装方式选择卡 ──
            var selectorCard = CreateCard("① 安装方式选择", parent.Width - 10);
            AddLabel(selectorCard, "请根据您的实际应用场景，选择相机的安装方式。");

            var optPanel = new FlowLayoutPanel
            {
                FlowDirection = FlowDirection.LeftToRight,
                AutoSize = true, Margin = new Padding(10, 10, 10, 10)
            };

            var optA = CreateOptionButton("✋\n眼在手上 (Eye-in-Hand)\n相机安装在运动机构末端", "eyeInHand", true);
            var optB = CreateOptionButton("👁\n眼在手外 (Eye-to-Hand)\n相机固定安装，视野覆盖工作区", "eyeToHand", false);

            optA.Click += (s, e) => { _installMode = "eyeInHand"; HighlightOption(optA, optB); };
            optB.Click += (s, e) => { _installMode = "eyeToHand"; HighlightOption(optB, optA); };

            optPanel.Controls.AddRange(new Control[] { optA, optB });
            selectorCard.Controls.Add(optPanel);
            parent.Controls.Add(selectorCard);

            // ── 九点示教 ──
            var card2 = CreateCard("🎯  九点示教设置", parent.Width - 10);
            AddLabel(card2, "只需示教 \"1\" 和 \"9\" 两个位置并发送。");
            AddLabel(card2, "系统将自动生成：旋转中心、九点其他点位，以及动态测试（米字 & 5×5点阵）所需点位。");

            // 九宫格示意
            var gridPanel = new TableLayoutPanel
            {
                ColumnCount = 3, RowCount = 3,
                Size = new Size(360, 240),
                Margin = new Padding(50, 10, 0, 10),
                CellBorderStyle = TableLayoutPanelCellBorderStyle.Single
            };
            for (int c = 0; c < 3; c++) gridPanel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.3f));
            for (int r = 0; r < 3; r++) gridPanel.RowStyles.Add(new RowStyle(SizeType.Percent, 33.3f));

            string[] pointLabels = { "1️⃣ 左上(手动)", "2 自动", "3 自动", "4 自动", "5️⃣ 中心(自动)", "6 自动", "7 自动", "8 自动", "9️⃣ 右下(手动)" };
            for (int i = 0; i < 9; i++)
            {
                var lbl = new Label
                {
                    Text = pointLabels[i], TextAlign = ContentAlignment.MiddleCenter,
                    Dock = DockStyle.Fill, Font = new Font("Microsoft YaHei", 9),
                    BackColor = (i == 0 || i == 8) ? Color.White : (i == 4) ? Color.FromArgb(255, 235, 59) : Color.FromArgb(248, 250, 252),
                    ForeColor = (i == 0 || i == 8 || i == 4) ? Color.Black : Color.Silver
                };
                gridPanel.Controls.Add(lbl, i % 3, i / 3);
            }
            card2.Controls.Add(gridPanel);

            AddCheckList(card2, new[] {
                "已完成\"1\"和\"9\"点示教并发送",
                "已设置安全速度（建议 10%）",
                "已确认运动路径无碰撞风险",
            });
            parent.Controls.Add(card2);
        }

        // ═════════════════════  Step 6：九点标定  ═════════════════════
        private void BuildStep6(FlowLayoutPanel parent)
        {
            var warn = CreateWarningCard("⚠️  安全提醒", "运动机构即将自动运动，请人员撤离至安全区域！", parent.Width - 10);
            parent.Controls.Add(warn);

            var card1 = CreateCard("🎯  九点标定进行中  ⏳", parent.Width - 10);
            AddStatusPanel(card1, new[] {
                ("当前标定点：", "9 / 9 ✓"),
                ("标定状态：", "计算中..."),
            });
            parent.Controls.Add(card1);

            var card2 = CreateCard("📊  九点标定结果（正常）", parent.Width - 10);
            AddGridResults(card2, new[] {
                ("RMS误差：", "0.68 像素 ✓", ""),
                ("最大误差点：", "点7 (0.92 像素) ✓", ""),
                ("X方向σ：", "0.38 像素 ✓", ""),
                ("Y方向σ：", "0.42 像素 ✓", ""),
            });
            AddSuccessLabel(card2, "✓ 标定精度优秀！所有指标均在正常范围内，可以继续进行步骤 7：动态测试。");
            parent.Controls.Add(card2);
        }

        // ═════════════════════  Step 7：动态测试  ═════════════════════
        private void BuildStep7(FlowLayoutPanel parent)
        {
            var warn = CreateWarningCard("⚠️  安全提醒", "运动机构将执行大范围运动，请保持安全距离。", parent.Width - 10);
            parent.Controls.Add(warn);

            var card1 = CreateCard("🚗  动态路径测试进行中  ⏳", parent.Width - 10);
            AddBulletList(card1, new[] {
                "阶段一：\"米\"字形路径运行 1 次",
                "阶段二：\"5×5等距点阵\"路径逐点运行 2 轮",
            });
            AddStatusPanel(card1, new[] {
                ("运动状态：", "已完成 ✓"),
                ("路径偏差均值：", "0.8 mm ✓"),
                ("重复性（σ）：", "0.3 mm ✓"),
            });
            parent.Controls.Add(card1);

            var card2 = CreateCard("✅  测试结果（优秀）", parent.Width - 10);
            AddBulletList(card2, new[] {
                "✓ 动态精度：路径偏差均值 0.8 mm，满足标准要求（≤ 1.5 mm）",
                "✓ 重复性：标准差 0.3 mm，重复定位精度良好",
                "✓ 稳定性：两轮测试结果一致，系统运动稳定",
            });
            AddSuccessLabel(card2, "👍 动态测试通过！得益于良好的九点标定精度（RMS 0.68像素），系统动态性能表现优异。可以继续进行旋转标定。");
            parent.Controls.Add(card2);
        }

        // ═════════════════════  Step 8：旋转标定  ═════════════════════
        private void BuildStep8(FlowLayoutPanel parent)
        {
            var card1 = CreateCard("🔄  旋转标定进行中  ⏳", parent.Width - 10);
            AddLabel(card1, "以中心点为旋转中心，执行 3次 70° 的旋转标定。");

            // 旋转示意（简化画板）
            var rotPanel = new Panel
            {
                Size = new Size(240, 240), Margin = new Padding(100, 10, 0, 10),
                BackColor = Color.FromArgb(240, 248, 255)
            };
            rotPanel.Paint += (s, e) =>
            {
                var g = e.Graphics;
                g.SmoothingMode = SmoothingMode.AntiAlias;
                int cx = 120, cy = 120, r = 100;
                using var dashPen = new Pen(Color.FromArgb(160, 196, 228), 2) { DashStyle = DashStyle.Dash };
                g.DrawEllipse(dashPen, cx - r, cy - r, r * 2, r * 2);

                // 红心
                g.FillEllipse(Brushes.Red, cx - 6, cy - 6, 12, 12);

                // 射线
                float[] angles = { -90, -20, 50, 120 };
                float[] opacities = { 255, 200, 150, 100 };
                string[] labels = { "0°", "70°", "140°", "210°" };
                for (int i = 0; i < angles.Length; i++)
                {
                    double rad = angles[i] * Math.PI / 180;
                    int ex = cx + (int)(r * Math.Cos(rad));
                    int ey = cy + (int)(r * Math.Sin(rad));
                    using var linePen = new Pen(Color.FromArgb((int)opacities[i], CLR_PRIMARY), 2);
                    g.DrawLine(linePen, cx, cy, ex, ey);
                    using var brush = new SolidBrush(Color.FromArgb((int)opacities[i], CLR_PRIMARY));
                    g.FillEllipse(brush, ex - 5, ey - 5, 10, 10);
                    g.DrawString(labels[i], new Font("Microsoft YaHei", 8, FontStyle.Bold), Brushes.SteelBlue, ex - 10, ey - 20);
                }
            };
            card1.Controls.Add(rotPanel);

            AddStatusPanel(card1, new[] {
                ("当前旋转角度：", "210° (3/3) ✓"),
                ("标定状态：", "计算中..."),
            });
            parent.Controls.Add(card1);

            var card2 = CreateCard("📊  旋转标定结果", parent.Width - 10);
            AddGridResults(card2, new[] {
                ("旋转中心偏差：", "0.52 像素 ✓", ""),
                ("角度精度：", "±0.08° ✓", ""),
                ("重复性误差：", "0.28 像素 ✓", ""),
                ("最大偏移：", "0.76 像素 ✓", ""),
            });
            AddSuccessLabel(card2, "✓ 精度优秀（< 1.0 像素）");
            parent.Controls.Add(card2);

            var card3 = CreateCard("✅  标定成功", parent.Width - 10, CLR_STATUS_BG);
            AddBulletList(card3, new[] {
                "✓ 旋转中心定位准确：偏差 0.52 像素，满足精度要求",
                "✓ 角度控制精确：角度精度 ±0.08°，旋转运动稳定",
                "✓ 重复性良好：多次旋转结果一致，系统可靠",
            });
            AddLabel(card3, "旋转标定验证通过！系统手眼标定精度达标，可以用于生产应用。", true);
            parent.Controls.Add(card3);
        }

        // ═════════════════════  Step 9：诊断报告  ═════════════════════
        private void BuildStep9(FlowLayoutPanel parent)
        {
            // 总结卡
            var card0 = CreateCard("✅  诊断完成", parent.Width - 10, CLR_STATUS_BG);
            AddLabel(card0, "系统整体状态：优秀 ✓", true);
            parent.Controls.Add(card0);

            // 诊断结果表格
            var card1 = CreateCard("📊  诊断结果汇总", parent.Width - 10);
            var dgv = new DataGridView
            {
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                RowHeadersVisible = false, AllowUserToAddRows = false,
                ReadOnly = true, BackgroundColor = Color.White, BorderStyle = BorderStyle.None,
                Height = 220, Margin = new Padding(5, 10, 5, 10),
                ColumnHeadersDefaultCellStyle = new DataGridViewCellStyle
                {
                    BackColor = Color.FromArgb(248, 249, 250),
                    Font = new Font("Microsoft YaHei", 9.5f, FontStyle.Bold),
                    Alignment = DataGridViewContentAlignment.MiddleCenter
                },
                DefaultCellStyle = new DataGridViewCellStyle
                {
                    Font = new Font("Microsoft YaHei", 9.5f),
                    Alignment = DataGridViewContentAlignment.MiddleCenter,
                    SelectionBackColor = Color.White, SelectionForeColor = Color.Black
                }
            };
            dgv.Columns.AddRange(new DataGridViewColumn[] {
                new DataGridViewTextBoxColumn { HeaderText = "检测项目", FillWeight = 30 },
                new DataGridViewTextBoxColumn { HeaderText = "测量值", FillWeight = 20 },
                new DataGridViewTextBoxColumn { HeaderText = "标准值", FillWeight = 20 },
                new DataGridViewTextBoxColumn { HeaderText = "状态", FillWeight = 15 },
            });
            var rows = new[] {
                new[] { "垂直度偏差", "0.6°", "< 1°", "✓ 正常" },
                new[] { "图像清晰度 (MTF)", "0.82", "> 0.7", "✓ 正常" },
                new[] { "信噪比 (SNR)", "45.6 dB", "> 40 dB", "✓ 正常" },
                new[] { "九点标定 RMS", "0.68 像素", "< 1.0 像素", "✓ 正常" },
                new[] { "动态路径偏差均值", "0.8 mm", "≤ 1.5 mm", "✓ 正常" },
                new[] { "旋转中心偏差", "0.52 像素", "< 1.0 像素", "✓ 正常" },
            };
            foreach (var r in rows)
            {
                int ri = dgv.Rows.Add(r);
                dgv.Rows[ri].Cells[3].Style.ForeColor = CLR_SUCCESS;
            }
            dgv.Width = parent.Width - 40;
            card1.Controls.Add(dgv);
            parent.Controls.Add(card1);

            // 维护建议
            var card2 = CreateCard("💡  维护建议", parent.Width - 10);
            AddBulletList(card2, new[] {
                "✓ 系统状态优秀：所有检测指标均达标，可以正常投入使用",
                "日常维护：定期清洁镜头和标定板，保持光学元件清洁",
                "定期检查：建议每月进行一次例行诊断，确保系统持续稳定运行",
                "记录保存：保存本次诊断报告，作为系统基线参考",
            });

            var btnExport = new Button
            {
                Text = "📥 导出完整报告", FlatStyle = FlatStyle.Flat,
                BackColor = CLR_PRIMARY, ForeColor = Color.White,
                Size = new Size(180, 38), Font = new Font("Microsoft YaHei", 10),
                Margin = new Padding(140, 15, 0, 10), Cursor = Cursors.Hand
            };
            btnExport.FlatAppearance.BorderSize = 0;
            btnExport.Click += (s, e) => MessageBox.Show("报告导出成功！", "提示", MessageBoxButtons.OK, MessageBoxIcon.Information);
            card2.Controls.Add(btnExport);
            parent.Controls.Add(card2);
        }

        // ────────────────────────────────────────────────────────────
        //  辅 助 方 法 —— 组件构建器
        // ────────────────────────────────────────────────────────────
        private FlowLayoutPanel CreateCard(string title, int width, Color? bgColor = null)
        {
            var card = new FlowLayoutPanel
            {
                FlowDirection = FlowDirection.TopDown,
                WrapContents = false,
                AutoSize = true,
                Width = width,
                BackColor = bgColor ?? CLR_CARD_BG,
                Margin = new Padding(0, 0, 0, 15),
                Padding = new Padding(20, 15, 20, 15),
            };
            card.Paint += (s, e) =>
            {
                using var pen = new Pen(Color.FromArgb(222, 226, 230));
                var rect = new Rectangle(0, 0, card.Width - 1, card.Height - 1);
                DrawRoundedRect(e.Graphics, rect, 8, pen, card.BackColor);
            };

            var titleLbl = new Label
            {
                Text = title, Font = new Font("Microsoft YaHei", 13, FontStyle.Bold),
                ForeColor = Color.FromArgb(44, 62, 80), AutoSize = true,
                Margin = new Padding(0, 0, 0, 12)
            };
            card.Controls.Add(titleLbl);
            return card;
        }

        private Panel CreateWarningCard(string title, string message, int width)
        {
            var card = new Panel
            {
                Size = new Size(width, 80), BackColor = CLR_WARNING_BG,
                Margin = new Padding(0, 0, 0, 15), Padding = new Padding(20, 15, 20, 15)
            };
            card.Paint += (s, e) =>
            {
                using var pen = new Pen(CLR_WARNING_BORDER);
                var rect = new Rectangle(0, 0, card.Width - 1, card.Height - 1);
                DrawRoundedRect(e.Graphics, rect, 8, pen, CLR_WARNING_BG);
            };
            var t = new Label
            {
                Text = title, Font = new Font("Microsoft YaHei", 12, FontStyle.Bold),
                AutoSize = true, Location = new Point(20, 10)
            };
            var m = new Label
            {
                Text = message, Font = new Font("Microsoft YaHei", 10, FontStyle.Bold),
                ForeColor = Color.FromArgb(120, 70, 0), AutoSize = true, Location = new Point(20, 40)
            };
            card.Controls.AddRange(new Control[] { t, m });
            return card;
        }

        private void AddLabel(FlowLayoutPanel parent, string text, bool bold = false)
        {
            parent.Controls.Add(new Label
            {
                Text = text, Font = new Font("Microsoft YaHei", 10, bold ? FontStyle.Bold : FontStyle.Regular),
                ForeColor = Color.FromArgb(51, 51, 51), AutoSize = true,
                MaximumSize = new Size(parent.Width - 50, 0),
                Margin = new Padding(0, 3, 0, 6)
            });
        }

        private void AddSuccessLabel(FlowLayoutPanel parent, string text)
        {
            var panel = new Panel
            {
                AutoSize = true, MinimumSize = new Size(parent.Width - 50, 40),
                BackColor = CLR_STATUS_BG, Margin = new Padding(0, 10, 0, 5),
                Padding = new Padding(15, 10, 15, 10)
            };
            panel.Controls.Add(new Label
            {
                Text = text, Font = new Font("Microsoft YaHei", 10, FontStyle.Bold),
                ForeColor = Color.FromArgb(46, 125, 50), AutoSize = true,
                MaximumSize = new Size(parent.Width - 80, 0)
            });
            parent.Controls.Add(panel);
        }

        private void AddStatusPanel(FlowLayoutPanel parent, (string Label, string Value)[] items)
        {
            var panel = new FlowLayoutPanel
            {
                FlowDirection = FlowDirection.TopDown,
                WrapContents = false,
                AutoSize = true,
                BackColor = CLR_STATUS_BG,
                Margin = new Padding(0, 10, 0, 10),
                Padding = new Padding(15, 10, 15, 10),
                Width = parent.Width - 50
            };
            panel.Paint += (s, e) =>
            {
                using var pen = new Pen(CLR_STATUS_BORDER);
                e.Graphics.DrawRectangle(pen, 0, 0, panel.Width - 1, panel.Height - 1);
            };
            foreach (var (label, value) in items)
            {
                var row = new FlowLayoutPanel { FlowDirection = FlowDirection.LeftToRight, AutoSize = true, BackColor = Color.Transparent, Margin = new Padding(0, 2, 0, 2) };
                row.Controls.Add(new Label { Text = label, Font = new Font("Microsoft YaHei", 10, FontStyle.Bold), AutoSize = true, ForeColor = Color.FromArgb(51, 51, 51) });
                row.Controls.Add(new Label { Text = value, Font = new Font("Microsoft YaHei", 10, FontStyle.Bold), AutoSize = true, ForeColor = CLR_SUCCESS });
                panel.Controls.Add(row);
            }
            parent.Controls.Add(panel);
        }

        private void AddBulletList(FlowLayoutPanel parent, string[] items)
        {
            foreach (var item in items)
            {
                parent.Controls.Add(new Label
                {
                    Text = "•  " + item, Font = new Font("Microsoft YaHei", 10),
                    ForeColor = Color.FromArgb(51, 51, 51), AutoSize = true,
                    MaximumSize = new Size(parent.Width - 60, 0),
                    Margin = new Padding(10, 3, 0, 3)
                });
            }
        }

        private void AddCheckList(FlowLayoutPanel parent, string[] items)
        {
            foreach (var item in items)
            {
                var row = new FlowLayoutPanel { FlowDirection = FlowDirection.LeftToRight, AutoSize = true, BackColor = Color.Transparent, Margin = new Padding(10, 2, 0, 2) };
                var cb = new CheckBox { Text = item, Font = new Font("Microsoft YaHei", 10), AutoSize = true };
                row.Controls.Add(cb);
                parent.Controls.Add(row);
            }
        }

        private void AddGridResults(FlowLayoutPanel parent, (string Label, string Value, string Note)[] items)
        {
            var grid = new TableLayoutPanel
            {
                ColumnCount = 2, AutoSize = true,
                BackColor = Color.FromArgb(248, 249, 250),
                Margin = new Padding(0, 5, 0, 10),
                Padding = new Padding(15, 10, 15, 10),
                CellBorderStyle = TableLayoutPanelCellBorderStyle.None
            };
            grid.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50));
            grid.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50));
            int row = 0;
            for (int i = 0; i < items.Length; i++)
            {
                int col = i % 2;
                if (col == 0) grid.RowStyles.Add(new RowStyle(SizeType.AutoSize));
                string text = items[i].Label + " " + items[i].Value;
                if (!string.IsNullOrEmpty(items[i].Note)) text += $"（{items[i].Note}）";
                var lbl = new Label
                {
                    Text = text, Font = new Font("Microsoft YaHei", 10),
                    ForeColor = CLR_SUCCESS, AutoSize = true, Margin = new Padding(5, 5, 5, 5)
                };
                grid.Controls.Add(lbl, col, row);
                if (col == 1) row++;
            }
            parent.Controls.Add(grid);
        }

        private Button CreateOptionButton(string text, string tag, bool selected)
        {
            var btn = new Button
            {
                Text = text, Tag = tag,
                Size = new Size(220, 120),
                FlatStyle = FlatStyle.Flat,
                BackColor = selected ? Color.FromArgb(234, 243, 255) : Color.FromArgb(250, 250, 250),
                Font = new Font("Microsoft YaHei", 10),
                Cursor = Cursors.Hand,
                Margin = new Padding(10),
                TextAlign = ContentAlignment.MiddleCenter
            };
            btn.FlatAppearance.BorderColor = selected ? CLR_PRIMARY : Color.FromArgb(220, 220, 220);
            btn.FlatAppearance.BorderSize = 2;
            return btn;
        }

        private void HighlightOption(Button selected, Button other)
        {
            selected.BackColor = Color.FromArgb(234, 243, 255);
            selected.FlatAppearance.BorderColor = CLR_PRIMARY;
            other.BackColor = Color.FromArgb(250, 250, 250);
            other.FlatAppearance.BorderColor = Color.FromArgb(220, 220, 220);
        }

        private Button CreateStyledButton(string text, Color bg, Color fg)
        {
            var btn = new Button
            {
                Text = text, FlatStyle = FlatStyle.Flat,
                BackColor = bg, ForeColor = fg,
                Size = new Size(140, 36),
                Font = new Font("Microsoft YaHei", 10),
                Cursor = Cursors.Hand
            };
            btn.FlatAppearance.BorderColor = bg == Color.White ? Color.FromArgb(200, 200, 200) : bg;
            btn.FlatAppearance.BorderSize = 1;
            return btn;
        }

        // ────────────────────────────────────────────────────────────
        //  绘 图 辅 助
        // ────────────────────────────────────────────────────────────
        private static void DrawRoundedRect(Graphics g, Rectangle rect, int radius, Pen pen, Color fill)
        {
            using var path = new GraphicsPath();
            path.AddArc(rect.X, rect.Y, radius * 2, radius * 2, 180, 90);
            path.AddArc(rect.Right - radius * 2, rect.Y, radius * 2, radius * 2, 270, 90);
            path.AddArc(rect.Right - radius * 2, rect.Bottom - radius * 2, radius * 2, radius * 2, 0, 90);
            path.AddArc(rect.X, rect.Bottom - radius * 2, radius * 2, radius * 2, 90, 90);
            path.CloseFigure();
            using var brush = new SolidBrush(fill);
            g.FillPath(brush, path);
            g.DrawPath(pen, path);
        }

        private static Region CreateRoundRegion(Size size, int radius)
        {
            using var path = new GraphicsPath();
            path.AddArc(0, 0, radius * 2, radius * 2, 180, 90);
            path.AddArc(size.Width - radius * 2, 0, radius * 2, radius * 2, 270, 90);
            path.AddArc(size.Width - radius * 2, size.Height - radius * 2, radius * 2, radius * 2, 0, 90);
            path.AddArc(0, size.Height - radius * 2, radius * 2, radius * 2, 90, 90);
            path.CloseFigure();
            return new Region(path);
        }
    }

    // ════════════════════════════════════════════════════════════════
    //  侧栏步骤控件
    // ════════════════════════════════════════════════════════════════
    public enum StepState { Default, Active, Completed }

    public class StepItem : Control
    {
        public int StepNumber { get; }
        private readonly string _title;
        private readonly string _desc;
        private StepState _state = StepState.Default;

        private static readonly Color CLR_ACTIVE_BG    = Color.FromArgb(227, 242, 253);
        private static readonly Color CLR_PRIMARY       = Color.FromArgb(33, 150, 243);
        private static readonly Color CLR_SUCCESS       = Color.FromArgb(39, 174, 96);
        private static readonly Color CLR_NUM_DEFAULT   = Color.FromArgb(224, 224, 224);
        private static readonly Color CLR_NUM_TEXT_DEF  = Color.FromArgb(102, 102, 102);

        public StepItem(int number, string title, string desc)
        {
            StepNumber = number;
            _title = title;
            _desc = desc;
            Size = new Size(255, 50);
            DoubleBuffered = true;
            Cursor = Cursors.Hand;
        }

        public void SetState(StepState state)
        {
            _state = state;
            Invalidate();
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            var g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.TextRenderingHint = System.Drawing.Text.TextRenderingHint.ClearTypeGridFit;

            // 背景
            Color bg = _state == StepState.Active ? CLR_ACTIVE_BG : Color.White;
            g.Clear(bg);

            // 活动态左边蓝条
            if (_state == StepState.Active)
                g.FillRectangle(new SolidBrush(CLR_PRIMARY), 0, 0, 3, Height);

            // 圆形数字
            Color circleBg = _state == StepState.Active ? CLR_PRIMARY :
                             _state == StepState.Completed ? CLR_SUCCESS : CLR_NUM_DEFAULT;
            Color circleFg = _state == StepState.Default ? CLR_NUM_TEXT_DEF : Color.White;
            g.FillEllipse(new SolidBrush(circleBg), 12, 11, 28, 28);
            using var numFont = new Font("Microsoft YaHei", 10, FontStyle.Bold);
            var numSize = g.MeasureString(StepNumber.ToString(), numFont);
            g.DrawString(StepNumber.ToString(), numFont, new SolidBrush(circleFg),
                12 + (28 - numSize.Width) / 2, 11 + (28 - numSize.Height) / 2);

            // 标题
            using var titleFont = new Font("Microsoft YaHei", 10, FontStyle.Regular);
            g.DrawString(_title, titleFont, Brushes.Black, 50, 8);

            // 描述
            using var descFont = new Font("Microsoft YaHei", 8, FontStyle.Regular);
            g.DrawString(_desc, descFont, new SolidBrush(Color.FromArgb(153, 153, 153)), 50, 28);

            // 完成勾号
            if (_state == StepState.Completed)
            {
                using var checkFont = new Font("Segoe UI", 14, FontStyle.Bold);
                g.DrawString("✓", checkFont, new SolidBrush(CLR_SUCCESS), Width - 30, 12);
            }
        }

        protected override void OnMouseEnter(EventArgs e) { if (_state == StepState.Default) BackColor = Color.FromArgb(248, 249, 250); base.OnMouseEnter(e); Invalidate(); }
        protected override void OnMouseLeave(EventArgs e) { BackColor = Color.White; base.OnMouseLeave(e); Invalidate(); }
    }
}
