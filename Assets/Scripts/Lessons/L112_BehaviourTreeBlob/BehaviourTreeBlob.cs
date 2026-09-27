// Урок 112. Дерево поведения в blob asset.
// Структура дерева общая для всех агентов типа → один blob (урок 020); у агента — только своё состояние.
// Дерево хранится плоским массивом узлов (без ссылок/классов) — так его можно обходить в Burst.
// Здесь упрощённый вариант: Selector/Sequence/Condition/Action, обход сверху каждый тик без «running»-памяти.

using Unity.Burst;
using Unity.Collections;
using Unity.Entities;

namespace GasStation.Lessons.L112
{
    public enum NodeType : byte { Selector, Sequence, IsHungry, IsDanger, Eat, Flee, Wander }

    public struct BtNode
    {
        public NodeType Type;
        public int FirstChild; // индекс первого ребёнка в массиве
        public int ChildCount;
    }

    public struct BehaviourTree
    {
        public BlobArray<BtNode> Nodes; // Nodes[0] — корень
    }

    public struct Brain : IComponentData
    {
        public BlobAssetReference<BehaviourTree> Tree;
        public float Hunger;
        public float Danger;
        public NodeType LastAction;
    }

    public static class BehaviourTreeBuilder
    {
        // Selector( Sequence(IsDanger, Flee), Sequence(IsHungry, Eat), Wander )
        public static BlobAssetReference<BehaviourTree> CreateDefault()
        {
            var builder = new BlobBuilder(Allocator.Temp);
            ref var root = ref builder.ConstructRoot<BehaviourTree>();
            var n = builder.Allocate(ref root.Nodes, 8);
            n[0] = new BtNode { Type = NodeType.Selector, FirstChild = 1, ChildCount = 3 };
            n[1] = new BtNode { Type = NodeType.Sequence, FirstChild = 4, ChildCount = 2 };
            n[2] = new BtNode { Type = NodeType.Sequence, FirstChild = 6, ChildCount = 2 };
            n[3] = new BtNode { Type = NodeType.Wander };
            n[4] = new BtNode { Type = NodeType.IsDanger };
            n[5] = new BtNode { Type = NodeType.Flee };
            n[6] = new BtNode { Type = NodeType.IsHungry };
            n[7] = new BtNode { Type = NodeType.Eat };
            var result = builder.CreateBlobAssetReference<BehaviourTree>(Allocator.Persistent);
            builder.Dispose();
            return result; // в бейкере — AddBlobAsset (урок 020)
        }
    }

    [BurstCompile]
    public partial struct BrainJob : IJobEntity
    {
        private void Execute(ref Brain brain)
        {
            ref var tree = ref brain.Tree.Value;
            Tick(ref tree, 0, ref brain);
        }

        // Рекурсия в Burst допустима; для глубоких деревьев лучше явный стек.
        private static bool Tick(ref BehaviourTree tree, int index, ref Brain brain)
        {
            var node = tree.Nodes[index];
            switch (node.Type)
            {
                case NodeType.Selector:
                    for (int i = 0; i < node.ChildCount; i++)
                        if (Tick(ref tree, node.FirstChild + i, ref brain)) return true;
                    return false;
                case NodeType.Sequence:
                    for (int i = 0; i < node.ChildCount; i++)
                        if (!Tick(ref tree, node.FirstChild + i, ref brain)) return false;
                    return true;
                case NodeType.IsHungry: return brain.Hunger > 0.6f;
                case NodeType.IsDanger: return brain.Danger > 0.5f;
                default: brain.LastAction = node.Type; return true; // действие
            }
        }
    }

    [BurstCompile]
    public partial struct BrainSystem : ISystem
    {
        public void OnCreate(ref SystemState state) => state.RequireForUpdate<Brain>();

        [BurstCompile]
        public void OnUpdate(ref SystemState state) => new BrainJob().ScheduleParallel();
    }
}
