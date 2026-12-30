type: fix

`NearestTo` now throws `InvalidOperationException` when the distance function returns `null`, instead of a `NullReferenceException` or a wrong result, and its documentation says that a `NaN` distance orders first.
