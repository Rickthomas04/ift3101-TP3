using GarbageCollection;
using GarbageCollection.Collectors;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Simulation
{
    internal static class ScenarioFactory
    {
        public const int SEED = 42;

        public const int MEMORY_CAPACITY = 8192;
        public const int SIZE_FACTOR = 4;

        public static EnvironmentMemory CreateMemory(int nbPartitions, Mutator mutator)
        {
            return new(MEMORY_CAPACITY, nbPartitions, mutator);
        }

        public static Scenario CreateScenarioA(EnvironmentMemory memory, IGarbageCollector collector, Mutator mutator)
        {

            string name = $"{collector.Name} (A)";
            GenerationData data = new()
            {
                NbTicks = 500,
                Generator = new(SEED),

                MinSize = 2,
                SizeProbabilities = [0.4, 0.3, 0.2, 0.05, 0.05],
                SizeFactor = SIZE_FACTOR,

                MinOldRoot = 2,
                OldRootProbabilities = [0.5, 0.4, 0.1],

                MinNewRoot = 1,
                NewRootProbabilities = [0.6, 0.3, 0.1],

                MinOldPerObject = 1,
                OldPerObjectProbabilities = [0.5, 0.5],

                MinNewPerObject = 0,
                NewPerObjectProbabilities = [0.75, 0.2, 0.05],
            };

            return new(name, memory, collector, mutator, data);
        }

        public static Scenario CreateScenarioB(EnvironmentMemory memory, IGarbageCollector collector, Mutator mutator)
        {

            string name = $"{collector.Name} (B)";
            GenerationData data = new()
            {
                NbTicks = 500,
                Generator = new(SEED),

                MinSize = 1,
                SizeProbabilities = [0.65, 0.2, 0.1, 0.05],
                SizeFactor = SIZE_FACTOR,

                MinOldRoot = 2,
                OldRootProbabilities = [0.3, 0.4, 0.3],

                MinNewRoot = 0,
                NewRootProbabilities = [0.4, 0.3, 0.3],

                MinOldPerObject = 2,
                OldPerObjectProbabilities = [0.4, 0.4, 0.2],

                MinNewPerObject = 0,
                NewPerObjectProbabilities = [0.8, 0.1, 0.1],
            };

            return new(name, memory, collector, mutator, data);
        }

        public static Scenario CreateScenarioC(EnvironmentMemory memory, IGarbageCollector collector, Mutator mutator)
        {

            string name = $"{collector.Name} (C)";
            GenerationData data = new()
            {
                NbTicks = 500,
                Generator = new(SEED),

                MinSize = 1,
                SizeProbabilities = [0.4, 0.3, 0.3],
                SizeFactor = SIZE_FACTOR,

                MinOldRoot = 1,
                OldRootProbabilities = [0.45, 0.3, 0.15, 0.1],

                MinNewRoot = 1,
                NewRootProbabilities = [0.5, 0.3, 0.2],

                MinNewPerObject = 1,
                NewPerObjectProbabilities = [0.5, 0.3, 0.2],

                MinOldPerObject = 2,
                OldPerObjectProbabilities = [0.7, 0.2, 0.1]


            };

            return new(name, memory, collector, mutator, data);
        }
    }
}
