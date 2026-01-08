using Proteomics;
using System;
using System.Collections.Generic;
using System.Linq;
using Omics.BioPolymer;
using Omics.Modifications;

namespace ProteoformSuiteInternal
{
    public class ProteinWithGoTerms : Protein
    {
        public List<string> AccessionList { get; set; }
        public List<goTerm> GoTerms { get; set; }
        public bool topdown_protein { get; set; }

        public ProteinWithGoTerms(string sequence, string accession, List<Tuple<string, string>> gene_names, IDictionary<int, List<Modification>> oneBasedModifications, List<TruncationProduct> proteolysisProducts, string name, string full_name, bool isDecoy, bool isContaminant, IEnumerable<DatabaseReference> databaseReferences, IEnumerable<goTerm> goTerms)
            : base(sequence, accession, geneNames: gene_names, oneBasedModifications: oneBasedModifications, proteolysisProducts: proteolysisProducts, name: name, fullName: full_name, isDecoy: isDecoy, isContaminant: isContaminant, databaseReferences: databaseReferences.ToList())
        {
            RestoreUnfilteredModifications();
            this.GoTerms = goTerms.ToList();
            this.AccessionList = new List<string> { accession };
        }

        /// <summary>
        /// Restore all modifications that were read in, including those that did not match their target amino acid.
        /// </summary>
        public void RestoreUnfilteredModifications()
        {
            OneBasedPossibleLocalizedModifications.Clear();
            foreach (var original in OriginalNonVariantModifications)
            {
                OneBasedPossibleLocalizedModifications[original.Key] = original.Value;
            }
        }
    }
}