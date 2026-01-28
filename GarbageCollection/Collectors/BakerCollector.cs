using System;
using System.Collections.Generic;
using System.Linq;
using System.Numerics;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;

namespace GarbageCollection.Collectors
{
    public class BakerCollector : IGarbageCollector
    {
        public string Name => "Baker";
        public static int NbPartitions => 1;

        private readonly EnvironmentMemory _memory;


        public List<int> objetsPasAtteint = new List<int>();

        public BakerCollector(EnvironmentMemory memory, Mutator mutator)
        {
            _memory = memory;

            mutator.Added += AjouterObjet;
        }

        public bool ShouldCollect()
        {
            int occupe = _memory.GetTotalUsedSpace();
            int total = _memory.Capacity;
            if (occupe >= 0.5 * total) return true; //on collecte quand la moitiée de la mémoire est utilisée
            return false;
        }

        public void Collect()
        {
            List<int> objetsVisites = new List<int>();
            List<int> objetsNonVisites = new List<int>(_memory.RootReferences);
            while (objetsNonVisites.Count() > 0)
            {
                int adresse = objetsNonVisites.First();
                objetsNonVisites.Remove(adresse);
                CollectableObject objet;
                if (_memory.TryDereference(adresse, out objet) && !Find(objetsVisites, adresse))
                {
                    objetsVisites.Add(adresse);
                    foreach (int adresseReference in objet.References)
                    {
                        if (Find(objetsPasAtteint, adresseReference))
                        {
                                objetsNonVisites.Add(adresseReference);
                        }
                    }
                }
            }
            List<int> tempList = new List<int>();
            foreach (int adresse in objetsPasAtteint)
            {
                CollectableObject objet;
                if (!_memory.TryDereference(adresse, out objet))
                {
                    tempList.Add(adresse);
                    continue;
                }

                if (!Find(objetsVisites, adresse))
                {
                    _memory.Free(adresse);
                    tempList.Add(adresse);
                }
            }
            foreach (int adresse in tempList)
            {
                objetsPasAtteint.Remove(adresse);
            }
        }

        private void AjouterObjet(int addresse)
        {
            objetsPasAtteint.Add(addresse);
        }

        private bool Find(List<int> liste, int adresse)
        {
            foreach (int objet in liste)
            {
                if (objet == adresse) return true;
            }
            return false;
        }
    }
}
