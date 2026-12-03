type: feature

Add `IsInRange(lowerBound, upperBound, RangeBounds bounds)` and the `[Flags]` enum `RangeBounds` (`IncludeBoth`, `ExcludeLower`, `ExcludeUpper`, `ExcludeBoth`) for half-open ranges such as `start <= day < end`. `IsBetween` and the two-bound `IsInRange` are unchanged: they are this overload with `ExcludeBoth` and `IncludeBoth`.
