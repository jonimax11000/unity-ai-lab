using System.Linq;
using NUnit.Framework;

namespace Warehouse.Tests
{
    public class WarehouseEnvTests
    {
        [Test]
        public void EveryLevelIsWellFormedAndSolvable()
        {
            foreach (var (name, rows) in Levels.All)
            {
                Assert.That(rows.All(r => r.Length == rows[0].Length), name);
                foreach (char unique in "RPD")
                    Assert.AreEqual(1, rows.Sum(r => r.Count(c => c == unique)), $"{name}: {unique}");
                var env = new WarehouseEnv(rows);
                Assert.That(env.ShortestPath(), Is.InRange(1, env.MaxSteps), name);
            }
        }

        [Test]
        public void PickingUpAndDeliveringEndsTheEpisode()
        {
            var env = new WarehouseEnv(new[] { "RPD" });
            var pickup = env.Step((int)Move.Right);
            Assert.AreEqual(WarehouseEnv.PickupReward, pickup.Reward);
            Assert.That(env.Carrying);
            var delivery = env.Step((int)Move.Right);
            Assert.AreEqual(WarehouseEnv.DeliverReward, delivery.Reward);
            Assert.That(delivery.Terminated && env.Delivered);
        }

        [Test]
        public void WallsBlockAndTrapsKill()
        {
            var env = new WarehouseEnv(new[] { "RXPD" });
            var bump = env.Step((int)Move.Left);
            Assert.AreEqual(WarehouseEnv.BumpReward, bump.Reward);
            Assert.AreEqual(0, env.X);
            var trap = env.Step((int)Move.Right);
            Assert.AreEqual(WarehouseEnv.TrapReward, trap.Reward);
            Assert.That(trap.Terminated && !env.Delivered);
        }

        [Test]
        public void StepLimitTruncatesWithoutTerminating()
        {
            var env = new WarehouseEnv(new[] { "RPD" });
            StepResult result = default;
            for (int i = 0; i < env.MaxSteps; i++) result = env.Step((int)Move.Up);
            Assert.That(result.Truncated && !result.Terminated);
        }
    }
}
