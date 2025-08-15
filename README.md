# Apriori Implementation

A generic, efficient implementation of the [Apriori algorithm](https://en.wikipedia.org/wiki/Apriori_algorithm) for association rule mining and product recommendation in C# programming language.


## Features

- **Generic:** Works with any item type (`T`).
- **Configurable:** Set minimum support and confidence thresholds.
- **Association Rule Generation:** Calculates support, confidence, and lift from transactions.
- **Recommendation API:** Suggests items based on the given cart using learned association rules.
- **XML Documentation:** All public APIs are fully documented for IntelliSense and doc generation.


## Example

```csharp
using Apriori.Sharp;

// Sample transactions
string[][] transactions = [
    ["Milk", "Bread", "Butter"],
    ["Beer", "Bread"],
    ["Milk", "Beer", "Bread", "Butter"],
    ["Bread", "Butter"]
];

// Create Apriori instance using minimum support and confidence values
var apriori = new Apriori<string>(minSupport: 0.5, minConfidence: 0.7);

// Learn association rules from transactions
apriori.Learn(transactions);

// Get recommendations for a cart
string[] cart = ["Bread"];
var recommendations = apriori.Recommend(cart);

Console.WriteLine("Recommendations: ");
foreach (var item in recommendations)
{
    Console.WriteLine($"  > {item}");
}
```


## License
This project is licensed under the terms of the MIT license. See the [LICENSE](LICENSE) file for details.
