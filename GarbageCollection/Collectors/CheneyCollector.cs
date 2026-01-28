using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GarbageCollection.Collectors
{
    public class CheneyCollector : IGarbageCollector
    {
        public string Name => "Cheney";
        public static int NbPartitions => 2;

        private readonly EnvironmentMemory _memory;


        private Dictionary<int, int> adresses = new();
        private int indexCourant = 0;

        public CheneyCollector(EnvironmentMemory memory, Mutator mutator)
        {
            _memory = memory;


        }

        public bool ShouldCollect()
        {

            int occupe = _memory.GetTotalUsedSpace();
            int total = _memory.Capacity;
            if (occupe >= 0.25 * total) return true; //on collecte quand 25% de la mémoire est utilisée (en réalité c'est 50% dû à la séparation de la mémoire en 2)
            return false;
        }

        public void Collect()
        {

            indexCourant = (indexCourant + 1) % 2;
            Partition partitionCourante = _memory.Partitions[indexCourant];
            partitionCourante.Clear();
            adresses.Clear();
            List<int> listeScan = new List<int>();

            for (int i = 0; i < _memory.RootReferences.Count; i++)
            {
                CollectableObject objet;
                int adresseAvant = _memory.RootReferences[i];
                if (adresses.TryGetValue(adresseAvant, out int existingCopy))
                {
                    _memory.RootReferences[i] = existingCopy;
                    continue;
                }
                if (_memory.TryDereference(adresseAvant, out objet))
                {
                    int adresseApres = partitionCourante.Size + partitionCourante.StartAddress - partitionCourante.FreeSpace;
                    partitionCourante.Store(objet, adresseApres);
                    adresses[adresseAvant] = adresseApres;
                    _memory.RootReferences[i] = adresseApres;
                    listeScan.Add(adresseApres);
                }
            }

            while (listeScan.Count > 0)
            {
                int addresse = listeScan.First();
                listeScan.Remove(addresse);
                CollectableObject objet;
                if (_memory.TryDereference(addresse, out objet))
                {
                    for (int i = 0; i < objet.References.Count; i++)
                    {
                        int referenceAvant = objet.References[i];
                        int reference;
                        if (adresses.TryGetValue(referenceAvant, out reference))
                        {
                            objet.References[i] = reference;
                            continue;
                        }
                        if (_memory.TryDereference(referenceAvant, out objet))
                        {
                            int adresseApres = partitionCourante.StartAddress + partitionCourante.Size - partitionCourante.FreeSpace;
                            partitionCourante.Store(objet, adresseApres);
                            adresses[referenceAvant] = adresseApres;
                            objet.References[i] = adresseApres;
                            listeScan.Add(adresseApres);
                        }
                    }
                }
            }
            _memory.WorkingPartition = partitionCourante;
        }

    }
}

