namespace Apriori.Sharp;

/// <summary>
/// Represents the context for Apriori algorithm to learn association rules and recommend items from transactions.
/// </summary>
/// <typeparam name="T">The type of items in transactions.</typeparam>
public sealed partial class Apriori<T> where T : notnull
{
    private readonly double _minSupport;
    private readonly double _minConfidence;
    private List<AssociationRule<T>> _associationRules = [];

    /// <summary>
    /// Initializes a new instance of the <see cref="Apriori{T}"/> type.
    /// </summary>
    /// <param name="minSupport">The minimum support threshold (0.0 to 1.0).</param>
    /// <param name="minConfidence">The minimum confidence threshold (0.0 to 1.0).</param>
    /// <exception cref="ArgumentOutOfRangeException">
    /// Thrown if <paramref name="minSupport"/> or <paramref name="minConfidence"/> are out of range.
    /// </exception>
    public Apriori(double minSupport, double minConfidence)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(minSupport, nameof(minSupport));
        ArgumentOutOfRangeException.ThrowIfGreaterThan(minSupport, 1.0, nameof(minSupport));

        ArgumentOutOfRangeException.ThrowIfNegative(minConfidence, nameof(minConfidence));
        ArgumentOutOfRangeException.ThrowIfGreaterThan(minConfidence, 1.0, nameof(minConfidence));

        _minSupport = minSupport;
        _minConfidence = minConfidence;
    }

    /// <summary>
    /// Learns association rules from the provided transactions.
    /// </summary>
    /// <param name="transactions">A span of transactions, each transaction is an array of items.</param>
    public void Learn(ReadOnlySpan<T[]> transactions)
    {
        _associationRules.Clear();
        _associationRules = Learner.Learn(_minSupport, _minConfidence, transactions);
    }

    /// <summary>
    /// Recommends items for a given cart based on learned association rules.
    /// </summary>
    /// <param name="cart">The items currently in the cart.</param>
    /// <param name="limit">The maximum number of recommendations to return.</param>
    /// <returns>A list of recommended items.</returns>
    public List<T> Recommend(T[] cart, int limit = int.MaxValue)
    {
        var recommendations = new List<T>();
        foreach (AssociationRule<T> rule in _associationRules)
        {
            if (rule.Antecedents.All((antecedent) => cart.Contains(antecedent)) && !cart.Contains(rule.Consequent))
            {
                recommendations.Add(rule.Consequent);

                if (recommendations.Count == limit)
                    break;
            }
        }

        return recommendations;
    }
}
