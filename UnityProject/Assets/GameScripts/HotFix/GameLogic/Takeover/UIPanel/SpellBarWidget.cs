using System;
using System.Collections.Generic;
using UnityEngine;

namespace GameLogic.Takeover
{
    /// <summary>显示玩家可用法术及其操作。</summary>
    public sealed class SpellBarWidget : ActionListWidget
    {
        /// <summary>法术栏当前生成的操作布局。</summary>
        private readonly List<TakeoverActionPlan> _plan = new List<TakeoverActionPlan>(8);
        /// <summary>法术栏查询和施法的战斗运行器。</summary>
        private BattleView _battleView;
        /// <summary>最近一次刷新使用的模拟实例。</summary>
        private BattleSimulation _lastSimulation;

        /// <summary>设置法术栏使用的战斗运行器。</summary>
        public void SetBattleView(BattleView battleView)
        {
            _battleView = battleView;
            Refresh();
        }

        /// <summary>刷新当前玩家可用的法术按钮。</summary>
        public void Refresh()
        {
            _plan.Clear();
            if (_battleView == null || _battleView.Simulation == null)
            {
                RefreshActionButtons(_plan, "none");
                return;
            }

            BattleSimulation simulation = _battleView.Simulation;
            if (_lastSimulation != simulation)
            {
                _lastSimulation = simulation;
                InvalidateActionButtons();
            }

            var human = simulation.State.Human;
            var spells = simulation.State.SpellSystem.AvailableSpells(human);
            for (int i = 0; i < spells.Count; i++)
            {
                var spell = spells[i];
                int cost = Mathf.RoundToInt(spell.Cost * human.ModMul(35));
                _plan.Add(new TakeoverActionPlan
                {
                    Name = $"Spell{spell.Id}",
                    Label = $"{spell.CnName}\n{(spell.SpellType == 2 ? "终极" : spell.Cost.ToString())}",
                    Position = new Vector2(-126f + i * 82f, 0f),
                    Size = new Vector2(76f, 40f),
                    FontSize = 11,
                    Click = () => _battleView.BeginSpellTarget(spell),
                    Enabled = () => _battleView.Simulation != null &&
                        (spell.SpellType == 2
                            ? _battleView.Simulation.State.Human.Ultimate + 0.0001f >=
                              _battleView.Simulation.State.Human.UltimateMax
                            : _battleView.Simulation.State.Human.Mana >= cost),
                });
            }

            RefreshActionButtons(_plan, $"spell:{simulation.State.LevelAssetId}");
        }
    }
}
