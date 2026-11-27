using System;
using Cysharp.Threading.Tasks;
using TEngine;
using UnityEngine;

namespace GameLogic.Takeover
{
    /// <summary>管理战斗窗口及其 HUD 组件。</summary>
    [Window(UILayer.UI, location: "BattleUI", fullScreen: true)]
    public sealed class BattleUI : UIWindow, ITakeoverFontSource
    {
        /// <summary>当前战斗界面绑定的运行器。</summary>
        private BattleView _battleView;
        /// <summary>战斗界面的 HUD 组件。</summary>
        private BattleHudWidget _battleHud;
        /// <summary>界面加载并持有的字体资源。</summary>
        private Font _font;

        /// <summary>负责驱动当前战斗表现的运行器。</summary>
        public BattleView BattleView => _battleView;
        /// <summary>界面使用的字体。</summary>
        public Font Font => _font;
        /// <summary>用于放置部队标记的界面层。</summary>
        public RectTransform SquadBadgeLayer => _battleHud?.SquadBadgeLayer;

        /// <summary>创建战斗窗口并初始化 HUD。</summary>
        protected override void OnCreate()
        {
            _battleView = UserData as BattleView;
            if (_battleView == null)
                throw new InvalidOperationException("BattleUI requires a BattleView.");

            _battleHud = CreateWidget<BattleHudWidget>(
                "m_rect_TakeoverRuntimeUI/BattleHudWidget");
            if (_battleHud == null)
                throw new InvalidOperationException("BattleUI prefab is missing its battle HUD.");

            _battleHud.BindBattleView(_battleView);
            _battleView.RegisterBattleUI(this);
            LoadFontAsync().Forget();
        }

        /// <summary>刷新战斗窗口及其运行器绑定。</summary>
        protected override void OnRefresh()
        {
            BattleView battleView = UserData as BattleView;
            if (battleView == null) return;
            if (_battleView != null && _battleView != battleView)
                _battleView.UnregisterBattleUI(this);
            _battleView = battleView;
            _battleHud?.BindBattleView(_battleView);
            _battleView.RegisterBattleUI(this);
        }

        /// <summary>销毁战斗窗口时释放字体资源。</summary>
        protected override void OnDestroy()
        {
            _battleView?.UnregisterBattleUI(this);
            UIResources.ReleaseFont(_font);
            _font = null;
        }

        /// <summary>显示战斗界面的 HUD。</summary>
        public void ShowBattle()
        {
            _battleHud?.ShowBattle();
        }

        /// <summary>通过 HUD 创建部队标记组件。</summary>
        public SquadBadgeWidget CreateSquadBadgeWidget()
        {
            return _battleHud != null ? _battleHud.CreateSquadBadge() : null;
        }

        /// <summary>通过 HUD 创建建筑标记组件。</summary>
        public BuildingBadgeWidget CreateBuildingBadgeWidget()
        {
            return _battleHud != null ? _battleHud.CreateBuildingBadge() : null;
        }

        /// <summary>异步加载字体并应用到战斗窗口。</summary>
        private async UniTask LoadFontAsync()
        {
            _font = await UIResources.LoadAndApplyFontAsync(
                gameObject, gameObject.GetCancellationTokenOnDestroy());
        }
    }
}
