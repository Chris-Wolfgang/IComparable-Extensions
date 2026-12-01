type: docs

The XML docs for `IsBetween` and `IsInRange` now say what a `null` bound does: it is passed to `CompareTo` unchanged, so for `string` a null lower bound means no lower limit and a null upper bound matches nothing.
