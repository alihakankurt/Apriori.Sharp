using System.Diagnostics.CodeAnalysis;

namespace Apriori.Sharp;

public sealed partial class Apriori<T>
{
    private ref struct Learner
    {
        private readonly double _minSupport;
        private readonly double _minConfidence;
        private readonly ReadOnlySpan<T[]> _transactions;
        private readonly HashSet<T> _products;
        private readonly Dictionary<T[], List<int>> _counts;
        private readonly List<List<T[]>> _candidatesList;
        private readonly Dictionary<T[], double> _candidateSupports;

        private Learner(double minSupport, double minConfidence, ReadOnlySpan<T[]> transactions)
        {
            _minSupport = minSupport;
            _minConfidence = minConfidence;
            _transactions = transactions;
            _products = new HashSet<T>();
            foreach (var transaction in _transactions)
                foreach (var product in transaction)
                    _products.Add(product);

            _counts = new Dictionary<T[], List<int>>(ArrayEqualityComparer.Instance);
            _candidatesList = new List<List<T[]>>();
            _candidateSupports = new Dictionary<T[], double>(ArrayEqualityComparer.Instance);
        }

        public static List<AssociationRule<T>> Learn(double minSupport, double minConfidence, ReadOnlySpan<T[]> transactions)
        {
            if (transactions.IsEmpty)
                return [];

            var learner = new Learner(minSupport, minConfidence, transactions);
            learner.GenerateFirstCandidates();
            learner.GenerateNextCandidates();
            return learner.GenerateAssociationRules();
        }

        private void GenerateFirstCandidates()
        {
            var productCounts = new Dictionary<T, List<int>>();
            for (int index = 0; index < _transactions.Length; index++)
            {
                foreach (var product in _transactions[index])
                {
                    if (!productCounts.TryGetValue(product, out List<int>? transactionIndices))
                    {
                        transactionIndices = new List<int>();
                        productCounts[product] = transactionIndices;
                    }

                    transactionIndices.Add(index);
                }
            }

            var candidates = new List<T[]>();
            foreach (T product in _products)
            {
                if (!productCounts.TryGetValue(product, out List<int>? transactionIndices) || transactionIndices.Count == 0)
                    continue;

                double productSupport = (double)transactionIndices.Count / _transactions.Length;

                if (productSupport >= _minSupport)
                {
                    var key = new T[] { product };
                    _counts.Add(key, transactionIndices);
                    _candidateSupports.Add(key, productSupport);
                    candidates.Add(key);
                }
            }

            _candidatesList.Add(candidates);
        }

        private void GenerateNextCandidates()
        {
            var candidates = _candidatesList.Last();
            for (int length = 2; candidates.Count > 0; length++)
            {
                var newCandidates = new List<T[]>();

                for (int index1 = 0; index1 < candidates.Count; index1++)
                {
                    for (int index2 = index1 + 1; index2 < candidates.Count; index2++)
                    {
                        T[] candidate1 = candidates[index1];
                        T[] candidate2 = candidates[index2];

                        if (!candidate1.SkipLast(1).SequenceEqual(candidate2.SkipLast(1)))
                            continue;

                        T newProduct;
                        T[] newCandidate;

                        if (candidate1[^1].GetHashCode() < candidate2[^1].GetHashCode())
                        {
                            newProduct = candidate2[^1];
                            newCandidate = [.. candidate1, newProduct];
                        }
                        else
                        {
                            newProduct = candidate1[^1];
                            newCandidate = [.. candidate2, newProduct];
                        }

                        if (newCandidate.Length == length && !_candidateSupports.ContainsKey(newCandidate))
                        {
                            var transactionIndices = new List<int>();
                            foreach (int index in _counts[candidate1])
                            {
                                if (_transactions[index].Contains(newProduct))
                                {
                                    transactionIndices.Add(index);
                                }
                            }

                            double candidateSupport = (double)transactionIndices.Count / _transactions.Length;

                            if (candidateSupport >= _minSupport)
                            {
                                _counts.Add(newCandidate, transactionIndices);
                                _candidateSupports.Add(newCandidate, candidateSupport);
                                newCandidates.Add(newCandidate);
                            }
                        }
                    }
                }

                if (newCandidates.Count == 0)
                    break;

                _candidatesList.Add(newCandidates);
            }
        }

        private List<AssociationRule<T>> GenerateAssociationRules()
        {
            var rules = new List<AssociationRule<T>>();

            for (int candidateListIndex = 1; candidateListIndex < _candidatesList.Count; candidateListIndex++)
            {
                foreach (var candidate in _candidatesList[candidateListIndex])
                {
                    foreach (T consequent in candidate)
                    {
                        T[] antecedent = candidate.Except([consequent]).ToArray();

                        double antecedentSupport = _candidateSupports[antecedent];
                        double consequentSupport = _candidateSupports[[consequent]];

                        double support = _candidateSupports[candidate];
                        double confidence = support / antecedentSupport;
                        double lift = support / (antecedentSupport * consequentSupport);

                        if (confidence >= _minConfidence)
                        {
                            rules.Add(new AssociationRule<T>(antecedent, consequent, support, confidence, lift));
                        }
                    }
                }
            }

            rules.Sort((rule1, rule2) => rule2.Lift.CompareTo(rule1.Lift));
            return rules;
        }

        private class ArrayEqualityComparer : IEqualityComparer<T[]>
        {
            public static ArrayEqualityComparer Instance;

            static ArrayEqualityComparer()
            {
                Instance = new ArrayEqualityComparer();
            }

            public bool Equals(T[]? array0, T[]? array1)
            {
                if (array0 is null || array1 is null)
                    return array0 is null && array1 is null;

                return array0.SequenceEqual(array1);
            }

            public int GetHashCode([DisallowNull] T[] array)
            {
                return array.Aggregate(0, (hash, item) => hash ^ item.GetHashCode());
            }
        }
    }
}
