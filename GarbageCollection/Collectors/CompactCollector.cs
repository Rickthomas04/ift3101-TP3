using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GarbageCollection.Collectors
{
    public class CompactCollector : IGarbageCollector
    {
        public string Name => "Compact";
        public static int NbPartitions => 1;

        private readonly EnvironmentMemory _memory;

        private int ticks = 0;
        private Dictionary<int, int> adresses = new();

        public CompactCollector(EnvironmentMemory memory, Mutator mutator)
        {
            _memory = memory;

        }

        public bool ShouldCollect()
        {
            ticks++;
            int occupe = _memory.GetTotalUsedSpace();
            int total = _memory.Capacity;
            if (occupe >= 0.5 * total || ticks > 150)
            {
                ticks = 0;
                return true; 
            } //on collecte quand la moitiée de la mémoire est utiliséeà 50 % ou que plus de 150 ticks on été passé sans collecte
            return false;
        }

        public void Collect()
        {
            List<int> objetsNonVisités = new List<int>(_memory.RootReferences);
            List<int> objetsAtteignable = new List<int>();
            while (objetsNonVisités.Count > 0)
            {
                int adresse = objetsNonVisités.First();
                objetsNonVisités.Remove(adresse);
                CollectableObject objet;
                if (_memory.TryDereference(adresse, out objet) && !Find(objetsAtteignable, adresse))
                {
                    objetsAtteignable.Add(adresse);
                    foreach (var reference in objet.References)
                    {
                        objetsNonVisités.Add(reference);
                    }
                }
            }
            Partition partitionCourante = _memory.WorkingPartition;
            int adresseCourante = partitionCourante.StartAddress;
            adresses.Clear();
            List<(int nouvelleAdresse, CollectableObject objet)> listeTuple = new List<(int nouvelleAdresse, CollectableObject objet)>();

            foreach(int adresse in objetsAtteignable)
            {
                if (_memory.TryDereference(adresse, out var obj))
                {
                    int nouvelleAdresse = adresseCourante;
                    adresses[adresse] = nouvelleAdresse;
                    listeTuple.Add((nouvelleAdresse, obj));
                    adresseCourante += obj.Size;
                }
            }
            List<int> tempListe = new(_memory.RootReferences);
            partitionCourante.Clear();
            foreach (var (adresse, objet) in listeTuple)
            {
                partitionCourante.Store(objet, adresse);
            }
            _memory.RootReferences.Clear();
            foreach (int adresseAvant in tempListe)
            {
                int nouvelleAdresse;
                if (adresses.TryGetValue(adresseAvant, out nouvelleAdresse))
                {
                    _memory.RootReferences.Add(nouvelleAdresse);
                }
            }

            foreach (int adresse in adresses.Values)
            {
                CollectableObject objet;
                if (_memory.TryDereference(adresse, out objet))
                {
                    for (int i = 0; i < objet.References.Count; i++)
                    {
                        int ancienneReference = objet.References[i];
                        int nouvelleReference;
                        if (adresses.TryGetValue(ancienneReference, out nouvelleReference))
                        {
                            objet.References[i] = nouvelleReference;
                        }
                        else
                        {
                            objet.References[i] = -1;
                        }
                    }
                    List<int> referencesEnlevee = new List<int>();
                    foreach (int reference in objet.References)
                    {
                        if(reference == -1) referencesEnlevee.Add(reference);
                    }
                    foreach(int reference in referencesEnlevee)
                    {
                        objet.References.Remove(reference);
                    }
                }
            }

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
