type: fix

`IsBetween`, `IsInRange`, `IsGreaterThan`, `IsGreaterThanOrEqualTo`, `IsLessThan`, `IsLessThanOrEqualTo` and `Clamp` now declare their bounds and `other` as nullable, so passing a `string?` variable no longer produces nullable warnings; `null` was already accepted. `Clamp` still returns `T`.
