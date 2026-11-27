using System.Collections.Generic;
using UnityEngine;

namespace GameLogic.Takeover
{
    /// <summary>战役地图上的节点及其邻接关系、占领状态和建筑状态。</summary>
    public sealed class MapNode
    {
        private BuildingState _building;

        /// <summary>对象的标识。</summary>
        public int Id;
        /// <summary>地图节点的配置键。</summary>
        public string Key;
        /// <summary>地图节点的类型。</summary>
        public NodeKind Kind;
        /// <summary>地图节点所属的区域编号。</summary>
        public int Loc;
        /// <summary>对象的所属方或所有者。</summary>
        public Faction Owner;
        /// <summary>对象在战场中的位置。</summary>
        public Vector2 Pos;
        /// <summary>该节点上的建筑状态。</summary>
        public BuildingState Building
        {
            get => _building;
            set
            {
                if (_building == value) return;
                if (_building != null && _building.Node == this)
                    _building.Node = null;
                _building = value;
                if (_building != null)
                    _building.Node = this;
            }
        }
        /// <summary>该节点的宝箱是否已被收集。</summary>
        public bool ChestCollected;
        /// <summary>与该节点相邻的地图节点。</summary>
        public readonly List<MapNode> Neighbours = new List<MapNode>();
        /// <summary>地图连接边的集合。</summary>
        public readonly List<MapEdge> Edges = new List<MapEdge>();

        /// <summary>节点上是否存在建筑。</summary>
        public bool HasBuilding => Building != null;
        /// <summary>判断节点建筑是否存在且属于指定阵营。</summary>
        public bool IsOwnedBy(Faction faction) => Building != null && Building.Owner == faction;
    }
}
